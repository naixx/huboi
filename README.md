# Hubo-i ASCOM driver, fixed

A rebuilt version of the Hubo-i ASCOM telescope driver for Rainbow Astro RST mounts. It does the same job as the vendor driver v2.0.17 with a fraction of the CPU, and it shuts down cleanly.

It installs next to the vendor driver as a separate ASCOM device, "Hubo-i (fixed)", so you can switch back at any time.

## The problem

The vendor driver keeps a CPU core busy for as long as a client is connected. Every time a client reads `Tracking`, `SideOfPier`, `SiderealTime` or the guide rates, the driver sends a query to the mount and spins in a loop until the answer arrives, 78 to 156 ms per read. Imaging programs read these properties every second or two, and each connected client adds its own spinning thread.

It also talks to the serial port through a slow wrapper, writes a trace log continuously whether you asked for one or not, and forces a garbage collection every second.

Separately, if the serial port cannot be opened, the driver process never exits and its window cannot be closed.

## Measured

Mini PC, Celeron J4125, NINA connected, tracking on, 60 s samples in the same NINA session:

| | Vendor v2.0.14 | Fixed |
|---|---|---|
| Driver CPU, of one core | 15.8% | 3.4% |
| Driver CPU, of the whole machine | 4.0% | 0.9% |
| Trace log written | 1.7 kB/s | none |

Laptop, i9-11900H, two scripted clients polling like NINA and PHD2:

| | Vendor v2.0.17 | Fixed |
|---|---|---|
| Driver CPU, of one core | 14.9% | 1.3-2.0% |
| Time to read `Tracking`, `SideOfPier`, guide rate | 67-155 ms | 0.2-0.3 ms |
| A 300 ms guide pulse lasts | 376-408 ms | 311-326 ms |

## What changed

- Reads return the last value received from the mount. Tracking state and pier side arrive with the regular poll; site coordinates and guide speed are refreshed every 20 poll cycles and right after you change them.
- The link to the mount is rewritten: one asynchronous reader, one poll loop, and a clean stop. It uses the serial port directly.
- `SiderealTime` no longer rebuilds the ASCOM astrometry engine on every read.
- The trace log is off by default. Turn it on with "Trace on" in the driver's setup dialog.
- Guide pulses are timed by a timer per pulse and no longer start a thread each.
- Waiting loops sleep and no longer spin.

The command strings sent to the mount and the parsing of its replies are the vendor's, unchanged.

## What behaves differently

- A port that cannot be opened makes `Connected = true` fail at once with an error for the client. The vendor driver shows a message box and blocks the client until someone clicks it.
- The driver window starts minimized when a client launches the driver, as vendor v2.0.14 did; v2.0.17 opens it. Restore it from the taskbar when you need the hand pad. A minimized window costs less CPU because nothing is repainted. It does not ask for attention on start, so its taskbar button does not flash.
- The driver window can be closed when no client is connected. While a client is connected, closing minimizes it.
- Mount status, motor load, temperatures and voltage in the window update every fifth poll cycle, a few seconds apart. Coordinates update every cycle as before.
- A slew the mount refuses or aborts is written to the event list in the window.
- The window title is "Hubo-i (fixed)" and the version line ends with "fix N".

## Install

Requirements: Windows, ASCOM Platform 6.5 or later.

1. Download `HuboiFix-Setup-<version>.exe` from the [Releases](https://github.com/naixx/huboi/releases) page and run it. It needs administrator rights. The setup is not code-signed, so Windows may warn about an unknown publisher. It copies the driver to `C:\Program Files (x86)\Common Files\ASCOM\Telescope\HuboiFix\` and registers it.
2. In your imaging program open the ASCOM chooser, pick **Hubo-i (fixed)**, and open its properties.
3. Set the COM port (or WiFi) and the mount type. Settings are not copied from the vendor driver, so enter the site elevation and parking positions again if you use them.

The vendor driver is not touched and stays in the chooser as "Hubo-i".

To remove it, uninstall "Hubo-i (fixed) ASCOM Telescope Driver" from Windows settings.

## What was tested

One mount, an RST-135E over USB, with ASCOM Platform 6.6 SP2 on Windows 10.

- Polling by two clients at once.
- Tracking on and off, guide pulses in all four directions, short moves on both axes, a slew, an abort, park, unpark, homing. The same script gives the same results with the vendor driver.
- 30 connect and disconnect pairs in one driver process, repeated start and exit, a client that goes away without disconnecting, a port held by another program. The driver process exits by itself every time.
- NINA 3.3 connected to the installed driver.
- Install, uninstall and reinstall with the setup.

## What was not tested

- WiFi connection.
- Other mount models.
- PHD2 guiding through this driver, and a full imaging night.
- Sync and star alignment, forced pier flip.
- A cable pulled or the mount switched off during a session.
- ASCOM Conform.
- ASCOM Platform versions other than 6.6 SP2.

Use it at your own risk and keep the vendor driver installed until you trust it.

## Build

You need Windows, the .NET SDK 8, MSBuild from Visual Studio or JetBrains Rider, and ASCOM Platform 6 installed in its default location (the projects reference its assemblies there).

```powershell
.\tools\build.ps1
.\tools\make-installer.ps1
```

The first builds `src\ASCOM.HUBOI.Telescope\bin\Release\`. The second also needs Inno Setup 6 and writes the setup to `dist\`.

## Repository

| Path | Contents |
|---|---|
| `src/` | The fixed driver: the server with the driver window (`ASCOM.HUBOI`) and the ASCOM telescope class (`ASCOM.HUBOI.Telescope`). |
| `installer/` | Inno Setup script. |
| `tests/` | PowerShell scripts that exercise a driver against a real mount: polling clients with CPU sampling, connection cycles, small motions. |
| `tools/` | Build and installer scripts, and the scripts used for the measurements above: `measure-cpu.ps1` samples a running driver's CPU per thread, `analyze-log.ps1` reads the vendor driver's trace log. |

The vendor's binaries and their decompiled sources are not in this repository.

## Rights

This is a modified build of someone else's driver, made from its decompiled code. The original driver belongs to its authors; its files name RainbowRobotics and webyouco. This project is not affiliated with them or endorsed by them.

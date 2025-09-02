# ComputerCraft-WS

An application for hosting [ComputerCraft](https://tweaked.cc/) code from your own computer without having to rely on PasteBin.

![Screenshot of an instance setup in progress.](example-instance.png)

# Why

I wanted an application to host my various ComputerCraft scripts with a straight forward interface and mininal setup.

On top of my personal desires I wanted something I could share with friends who were less technically inclined that also wanted to sync scripts to Minecraft servers out of their control without having to transfer via PasteBin one file at a time.

After years of on-and-off development I'm not too sure if I ever achived everything I set out to accomplish with this project, but it's fairly feature full in my opinion.

## Note(s)

- This is an older project and I have not reorganized things in quite some time
- Implemented using `System.Net.HttpListener` before I knew of its limitations
- Runs on .NET Framework 4.x
- Lack of documentation for the protocol and `ws-monitor` commands

# Current and planned features

## Current features

- Included ComputerCraft program for connecting and fetching scripts
- Manage 'instances' or collections of scripts
- Optional password for instances
- Live view of exposed scripts in configured path
- Real-time updates of local scripts sent over WebSocket to ComputerCraft connections
- Included [ngrok](https://ngrok.com/) agent for exposing to the internet

## Planned features

- Built-in documentation for the `ws-monitor` syncing tool
- Bi-directional real-time syncing
- Update to ASP.NET's Minimal API instead of built-in `System.Net.HttpListener`
- Better security _(e.g. SSL, basic auth, bearer auth, etc.)_

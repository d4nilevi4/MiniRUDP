# MiniRUDP

> **Status: work in progress.**

A learning implementation of reliability over UDP in C# / .NET 10. I'm writing it from scratch to understand how game networking actually works — virtual connections, sequence/ack, delivery channels. The goal isn't to ship another networking library, it's to understand each piece by building it by hand.

The foundation is [Glenn Fiedler's articles](https://gafferongames.com/) (the `game_networking` and `building_game_networking_protocol` series): the packet format, the sequence/ack math, and the timings all come from there. I also look at [LiteNetLib](https://github.com/revenantx/litenetlib) for inspiration — its overall structure, its delivery channels, etc.
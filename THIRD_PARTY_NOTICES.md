# Third-party notices

SteamLaunch uses the following public NuGet packages. Versions and transitive
dependencies are recorded in `packages.lock.json`.

| Package | Version | License | Source |
| --- | --- | --- | --- |
| Gameloop.Vdf | 0.6.2 | MIT | [shravan2x/Gameloop.Vdf](https://github.com/shravan2x/Gameloop.Vdf) |
| Gameloop.Vdf.JsonConverter | 0.2.1 | MIT | [shravan2x/Gameloop.Vdf.JsonConverter](https://github.com/shravan2x/Gameloop.Vdf.JsonConverter) |
| Newtonsoft.Json | 13.0.4 | MIT | [JamesNK/Newtonsoft.Json](https://github.com/JamesNK/Newtonsoft.Json) |

The following MIT terms apply to these components, retaining their notices:

- Gameloop.Vdf: Copyright (c) 2016 Shravan Rajinikanth.
- Gameloop.Vdf.JsonConverter: Copyright (c) 2016 Shravan Rajinikanth; NuGet
  package metadata additionally states Copyright 2017 Shravan Rajinikanth.
- Newtonsoft.Json: Copyright (c) 2007 James Newton-King; NuGet package metadata
  additionally states Copyright 2008 James Newton-King.

> Permission is hereby granted, free of charge, to any person obtaining a copy
> of this software and associated documentation files (the "Software"), to deal
> in the Software without restriction, including without limitation the rights
> to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
> copies of the Software, and to permit persons to whom the Software is
> furnished to do so, subject to the following conditions:
>
> The above copyright notice and this permission notice shall be included in all
> copies or substantial portions of the Software.
>
> THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
> IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
> FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
> AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
> LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
> OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
> SOFTWARE.

Self-contained publishing also includes the .NET runtime. Its license and
third-party notices are copied from the resolved runtime pack by
`scripts/Publish.ps1`. These notices cover components distributed with that
runtime and must stay with the portable bundle.

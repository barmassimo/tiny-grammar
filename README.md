TinyGrammar
===========

TinyGrammar is a minimalistic implementation of Chomsky's [generative grammar](https://en.wikipedia.org/wiki/Generative_grammar).

The generator creates random sentences starting from a grammar definition; it can be used as a library or via command line.

Grammar rules can be added programmaticaly or stored on a text file in a very intuitive format - [here's an example](Examples/grammarExample.txt).

## Live examples

Try three generators built with Tiny Grammar:

* [Tecnichese Generator](https://www.massimobarbieri.it/projects/tecnichese/) is a funny nonsense-technical Italian sentence generator.

* [Hydra code Generator](https://www.massimobarbieri.it/music/hydra-generator/) generates code for live visuals.

* [Sonic Pi Generator](https://www.massimobarbieri.it/music/sonic-pi-generator/) is a generator of code for [Sonic Pi](http://sonic-pi.net), the "Live Coding Music Synth" created by Sam Aaron.

The three grammar definitions are in [Examples](Examples/).

## Environment

Requires the .NET 10 SDK. The library and CLI have no external dependencies. Tests use xUnit.

```sh
dotnet build
dotnet test
dotnet run --project MB.TinyGrammar.ConsoleApplication -- Examples/grammarExample.txt
```

## License

GNU GENERAL PUBLIC LICENSE V 3

Copyright (C) [Massimo Barbieri](https://www.massimobarbieri.it/)

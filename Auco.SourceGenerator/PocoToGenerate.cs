using System;
using System.Collections.Generic;
using System.Text;

namespace Auco.SourceGenerator;

public readonly record struct PocoToGenerate
{
    public readonly string Name;

    public PocoToGenerate(string name)
    {
        Name = name;
    }
}

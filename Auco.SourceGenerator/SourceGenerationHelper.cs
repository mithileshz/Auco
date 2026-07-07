using System;
using System.Collections.Generic;
using System.Text;

namespace Auco.SourceGenerator;

public static class SourceGenerationHelper
{
    public const string Attribute = @"
namespace Auco.PocoGenerator
{
    [System.AttributeUsage(System.AttributeTargets.Enum)]
    public class PocoExtensionsAttribute : System.Attribute
    {
    }
}";
}
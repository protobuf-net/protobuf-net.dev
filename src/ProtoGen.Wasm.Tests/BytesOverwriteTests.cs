using Xunit;

namespace ProtoGen.Wasm.Tests;

/// <summary>
/// Pins that the shipped engine (protobuf-net.Reflection 3.4.57 or later) gives a singular bytes
/// field last-one-wins semantics in generated C#, as .proto means; earlier engines left protobuf-net
/// appending each occurrence.
/// </summary>
public class BytesOverwriteTests
{
    [Fact]
    public void ASingularBytesFieldOverwrites()
    {
        var response = Codegen.Generate(new GenerateRequest
        {
            Schema = """
                syntax = "proto3";
                message Blob {
                  bytes data = 1;
                  repeated bytes chunks = 2;
                }
                """,
        });

        Assert.Null(response.Exception);
        Assert.DoesNotContain(response.Errors, e => e.IsError);
        var text = Assert.Single(response.Files).Text;

        // once, on `data`: OverwriteList on a repeated member would mean "clear the collection"
        var first = text.IndexOf("OverwriteList = true", System.StringComparison.Ordinal);
        Assert.True(first >= 0, "OverwriteList = true was not emitted");
        Assert.Equal(-1, text.IndexOf("OverwriteList = true", first + 1, System.StringComparison.Ordinal));
        Assert.Contains("@\"data\"", text.Substring(text.LastIndexOf('[', first), first - text.LastIndexOf('[', first)));
    }
}

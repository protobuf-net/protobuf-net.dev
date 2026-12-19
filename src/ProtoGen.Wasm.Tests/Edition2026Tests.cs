using Xunit;

namespace ProtoGen.Wasm.Tests;

/// <summary>
/// Pins that the engine version the site ships understands edition 2026, which needs
/// protobuf-net.Reflection 3.4.56 or later: accepting it, and enforcing what it changes.
/// </summary>
public class Edition2026Tests
{
    [Fact]
    public void AnEdition2026SchemaGeneratesCode()
    {
        var response = Codegen.Generate(new GenerateRequest
        {
            Schema = """
                edition = "2026";
                package shipping;

                export message Parcel {
                  int32 weight_grams = 1;
                  Size size = 2;
                  enum Size {
                    SIZE_UNSPECIFIED = 0;
                    SIZE_SMALL = 1;
                  }
                }

                local message Carrier {
                  export enum Code {
                    CODE_UNSPECIFIED = 0;
                    CODE_POST = 1;
                  }
                  reserved 1 to max;
                }
                """,
        });

        Assert.Null(response.Exception);
        Assert.DoesNotContain(response.Errors, e => e.IsError);
        Assert.Contains(response.Files, f => f.Text.Contains("class Parcel"));
    }

    [Fact]
    public void TheEdition2026NamingRulesAreEnforced()
    {
        var response = Codegen.Generate(new GenerateRequest
        {
            Schema = """
                edition = "2026";
                message Parcel {
                  int32 weight_grams = 1;
                  bool has_weight_grams = 2;
                }
                """,
        });

        var error = Assert.Single(response.Errors, e => e.IsError);
        Assert.Equal(4, error.LineNumber);
    }
}

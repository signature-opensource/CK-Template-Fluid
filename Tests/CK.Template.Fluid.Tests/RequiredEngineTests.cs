using CK.Setup;
using NUnit.Framework;
using Shouldly;
using System.Linq;

namespace CK.Template.Fluid.Tests;

[TestFixture]
public class RequiredEngineTests
{
    // The engines of a Builder are the [RequiredEngine] closure of the packages of its Apps (the configurator computes
    // them): CK.Template.Fluid declares the engine of its attributes.
    [Test]
    public void CK_Template_Fluid_requires_its_engine()
    {
        typeof( FluidTemplateAttribute ).Assembly.GetCustomAttributesData()
                                         .Where( d => d.AttributeType == typeof( RequiredEngineAttribute ) )
                                         .Select( d => (string?)d.ConstructorArguments[0].Value )
                                         .ShouldContain( "CK.Template.Fluid.Engine" );
    }
}

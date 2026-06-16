using System;
using System.Collections.Generic;
using System.Linq;
using CodingTask;
using NUnit.Framework;

namespace CodingTask.Test;

public class BeginnersTest
{
    private const double Precision = 1e-4;

    [TestCase("0,0;3,0;0,4", 12.0, 6.0, 1.0, 2.5)]
    [TestCase("0,0;4,0;2,3", 11.2111, 6.0, 1.0703, 2.0833)]
    public void Triangle_CalculatesGeometry_Correctly(string coords, double expPerimeter, double expArea, double expInradius, double expOutradius)
    {
        Triangle t = Triangle.Parse(coords);

        Assert.AreEqual(expPerimeter, t.GetPerimeter(), Precision, "Perimeter incorrect");
        Assert.AreEqual(expArea, t.GetArea(), Precision, "Square incorrect");
        Assert.AreEqual(expInradius, t.GetInradius(), Precision, "Inner circle radius is incorrect");
        Assert.AreEqual(expOutradius, t.GetOutradius(), Precision, "Outer circle radius is incorrect");
    }

    [TestCase("0,0;0,0;5,5")]
    [TestCase("0,0;1,1;2,2")]
    public void Triangle_InvalidPoints_ThrowsArgumentException(string invalidCoords)
    {
        Assert.Throws<ArgumentException>(() => Triangle.Parse(invalidCoords));
    }

    [Test]
    public void Triangle_ToString_ReturnsFormattedString()
    {
        Triangle t = Triangle.Parse("1,1;2,2;3,1");
        Assert.AreEqual("1,1;2,2;3,1", t.ToString());
    }
}
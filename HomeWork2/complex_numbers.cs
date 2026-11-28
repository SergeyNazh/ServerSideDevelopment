using System.Globalization;

namespace Hw2;

public readonly record struct ComplexNumber(double Real, double Imaginary)
{
    public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b) =>
        new(a.Real + b.Real, a.Imaginary + b.Imaginary);

    public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b) =>
        new(a.Real - b.Real, a.Imaginary - b.Imaginary);

    public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b) =>
        new(a.Real * b.Real - a.Imaginary * b.Imaginary,
            a.Real * b.Imaginary + a.Imaginary * b.Real);

    public static ComplexNumber operator /(ComplexNumber a, ComplexNumber b)
    {
        double denominator = b.Real * b.Real + b.Imaginary * b.Imaginary;
        if (denominator == 0) throw new DivideByZeroException();
        return new((a.Real * b.Real + a.Imaginary * b.Imaginary) / denominator,
            (a.Imaginary * b.Real - a.Real * b.Imaginary) / denominator);
    }

    public ComplexNumber Mod() => new(double.Hypot(Real, Imaginary), 0);

    public override string ToString()
    {
        double real = Math.Round(Real, 2);
        double imaginary = Math.Round(Imaginary, 2);
        return string.Create(CultureInfo.InvariantCulture,
            $"{(real == 0 ? 0 : real):F2}{(imaginary < 0 ? "-" : "+")}{Math.Abs(imaginary):F2}i");
    }
}

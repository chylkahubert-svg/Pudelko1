using System.Collections;
using System.Globalization;

namespace PudelkoLibrary
{
    public enum UnitOfMeasure
    {
        milimeter,
        centimeter,
        meter
    }

    public sealed class Pudelko : IFormattable, IEquatable<Pudelko>, IEnumerable<double>
    {
        private readonly double a; // meters
        private readonly double b; // meters
        private readonly double c; // meters

        private const double MaxDimension = 10.0; // meters
        private const double Epsilon = 1e-9;

        #region Constructors

        private Pudelko(double aMeters, double bMeters, double cMeters)
        {
            ValidateDimension(aMeters);
            ValidateDimension(bMeters);
            ValidateDimension(cMeters);

            a = aMeters;
            b = bMeters;
            c = cMeters;
        }

        public Pudelko(
            double a = 0.1,
            double b = 0.1,
            double c = 0.1,
            UnitOfMeasure unit = UnitOfMeasure.meter)
        {
            // Ten konstruktor służy głównie jako "pełny" – ale wymagania mówią
            // o domyślnym pudełku 10cm x 10cm x 10cm oraz o "brakujących" wymiarach.
            // Dlatego lepiej używać przeciążeń poniżej, a ten zostawić jako ogólny.
            double aM = ConvertToMeters(a, unit);
            double bM = ConvertToMeters(b, unit);
            double cM = ConvertToMeters(c, unit);

            ValidateDimension(aM);
            ValidateDimension(bM);
            ValidateDimension(cM);

            this.a = aM;
            this.b = bM;
            this.c = cM;
        }

        public Pudelko(double a, double b, UnitOfMeasure unit = UnitOfMeasure.meter)
            : this(
                ConvertToMeters(a, unit),
                ConvertToMeters(b, unit),
                ConvertToMeters(0.1, UnitOfMeasure.meter)) // 10 cm
        {
        }

        public Pudelko(double a, UnitOfMeasure unit = UnitOfMeasure.meter)
            : this(
                ConvertToMeters(a, unit),
                ConvertToMeters(0.1, UnitOfMeasure.meter),
                ConvertToMeters(0.1, UnitOfMeasure.meter))
        {
        }

        public Pudelko(UnitOfMeasure unit = UnitOfMeasure.meter)
            : this(
                ConvertToMeters(0.1, UnitOfMeasure.meter),
                ConvertToMeters(0.1, UnitOfMeasure.meter),
                ConvertToMeters(0.1, UnitOfMeasure.meter))
        {
        }

        private static double ConvertToMeters(double value, UnitOfMeasure unit)
        {
            return unit switch
            {
                UnitOfMeasure.meter => value,
                UnitOfMeasure.centimeter => value / 100.0,
                UnitOfMeasure.milimeter => value / 1000.0,
                _ => throw new ArgumentOutOfRangeException(nameof(unit))
            };
        }

        private static void ValidateDimension(double dim)
        {
            if (dim <= 0 || dim > MaxDimension)
                throw new ArgumentOutOfRangeException(nameof(dim), "Dimension must be > 0 and <= 10 m.");
        }

        #endregion

        #region Properties

        public double A => Math.Round(a, 3);
        public double B => Math.Round(b, 3);
        public double C => Math.Round(c, 3);

        public double Objetosc => Math.Round(a * b * c, 9);

        public double Pole => Math.Round(2 * (a * b + a * c + b * c), 6);

        #endregion

        #region ToString / IFormattable

        public override string ToString()
        {
            return ToString("m", CultureInfo.InvariantCulture);
        }

        public string ToString(string format)
        {
            return ToString(format, CultureInfo.InvariantCulture);
        }

        public string ToString(string format, IFormatProvider formatProvider)
        {
            format ??= "m";
            format = format.ToLowerInvariant();

            formatProvider ??= CultureInfo.InvariantCulture;

            double factor;
            string unit;
            string numberFormat;

            switch (format)
            {
                case "m":
                    factor = 1.0;
                    unit = "m";
                    numberFormat = "F3";
                    break;
                case "cm":
                    factor = 100.0;
                    unit = "cm";
                    numberFormat = "F1";
                    break;
                case "mm":
                    factor = 1000.0;
                    unit = "mm";
                    numberFormat = "F0";
                    break;
                default:
                    throw new FormatException("Unsupported format. Use \"m\", \"cm\" or \"mm\".");
            }

            string aStr = (a * factor).ToString(numberFormat, formatProvider);
            string bStr = (b * factor).ToString(numberFormat, formatProvider);
            string cStr = (c * factor).ToString(numberFormat, formatProvider);

            return $"{aStr} {unit} × {bStr} {unit} × {cStr} {unit}";
        }

        #endregion

        #region Equality / IEquatable / Operators

        public bool Equals(Pudelko? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            var dims1 = GetSortedDimensions();
            var dims2 = other.GetSortedDimensions();

            for (int i = 0; i < 3; i++)
            {
                if (Math.Abs(dims1[i] - dims2[i]) > Epsilon)
                    return false;
            }

            return true;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Pudelko);
        }

        public override int GetHashCode()
        {
            var dims = GetSortedDimensions();
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + dims[0].GetHashCode();
                hash = hash * 23 + dims[1].GetHashCode();
                hash = hash * 23 + dims[2].GetHashCode();
                return hash;
            }
        }

        private double[] GetSortedDimensions()
        {
            var arr = new[] { a, b, c };
            Array.Sort(arr);
            return arr;
        }

        public static bool operator ==(Pudelko? left, Pudelko? right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }

        public static bool operator !=(Pudelko? left, Pudelko? right)
        {
            return !(left == right);
        }

        #endregion

        #region Operator +

        public static Pudelko operator +(Pudelko p1, Pudelko p2)
        {
            if (p1 is null || p2 is null)
                throw new ArgumentNullException();

            // Brute-force minimal bounding box by trying permutations and packing along each axis
            var dims1 = new[] { p1.a, p1.b, p1.c };
            var dims2 = new[] { p2.a, p2.b, p2.c };

            var perms1 = GetPermutations(dims1);
            var perms2 = GetPermutations(dims2);

            double bestVolume = double.MaxValue;
            (double x, double y, double z) best = (0, 0, 0);

            foreach (var d1 in perms1)
            {
                foreach (var d2 in perms2)
                {
                    // pack along X
                    TryCandidate(d1[0] + d2[0], Math.Max(d1[1], d2[1]), Math.Max(d1[2], d2[2]));
                    // pack along Y
                    TryCandidate(Math.Max(d1[0], d2[0]), d1[1] + d2[1], Math.Max(d1[2], d2[2]));
                    // pack along Z
                    TryCandidate(Math.Max(d1[0], d2[0]), Math.Max(d1[1], d2[1]), d1[2] + d2[2]);
                }
            }

            void TryCandidate(double x, double y, double z)
            {
                double vol = x * y * z;
                if (vol < bestVolume - Epsilon)
                {
                    bestVolume = vol;
                    best = (x, y, z);
                }
            }

            return new Pudelko(best.x, best.y, best.z, UnitOfMeasure.meter);
        }

        private static IEnumerable<double[]> GetPermutations(double[] dims)
        {
            // 3! = 6 permutations
            yield return new[] { dims[0], dims[1], dims[2] };
            yield return new[] { dims[0], dims[2], dims[1] };
            yield return new[] { dims[1], dims[0], dims[2] };
            yield return new[] { dims[1], dims[2], dims[0] };
            yield return new[] { dims[2], dims[0], dims[1] };
            yield return new[] { dims[2], dims[1], dims[0] };
        }

        #endregion

        #region Conversions

        public static explicit operator double[](Pudelko p)
        {
            if (p is null) throw new ArgumentNullException(nameof(p));
            return new[] { p.A, p.B, p.C };
        }

        public static implicit operator Pudelko((int a, int b, int c) dims)
        {
            // values in millimeters
            double aM = dims.a / 1000.0;
            double bM = dims.b / 1000.0;
            double cM = dims.c / 1000.0;
            return new Pudelko(aM, bM, cM, UnitOfMeasure.meter);
        }

        #endregion

        #region Indexer

        public double this[int index]
        {
            get
            {
                return index switch
                {
                    0 => A,
                    1 => B,
                    2 => C,
                    _ => throw new IndexOutOfRangeException()
                };
            }
        }

        #endregion

        #region IEnumerable

        public IEnumerator<double> GetEnumerator()
        {
            yield return A;
            yield return B;
            yield return C;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

        #region Parse

        public static Pudelko Parse(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                throw new ArgumentNullException(nameof(s));

            // Example: "2.500 m × 9.321 m × 0.100 m"
            var parts = s.Split('×', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3)
                throw new FormatException("Invalid box format.");

            double[] dimsMeters = new double[3];

            for (int i = 0; i < 3; i++)
            {
                var tokens = parts[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (tokens.Length != 2)
                    throw new FormatException("Invalid dimension format.");

                if (!double.TryParse(tokens[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                    throw new FormatException("Invalid numeric value.");

                string unit = tokens[1];

                UnitOfMeasure u = unit switch
                {
                    "m" => UnitOfMeasure.meter,
                    "cm" => UnitOfMeasure.centimeter,
                    "mm" => UnitOfMeasure.milimeter,
                    _ => throw new FormatException("Unknown unit.")
                };

                dimsMeters[i] = ConvertToMeters(value, u);
            }

            return new Pudelko(dimsMeters[0], dimsMeters[1], dimsMeters[2], UnitOfMeasure.meter);
        }

        #endregion
    }

    public static class PudelkoExtensions
    {
        public static Pudelko Kompresuj(this Pudelko p)
        {
            if (p is null) throw new ArgumentNullException(nameof(p));

            double edge = Math.Cbrt(p.Objetosc); // in meters
            return new Pudelko(edge, edge, edge, UnitOfMeasure.meter);
        }
    }
}

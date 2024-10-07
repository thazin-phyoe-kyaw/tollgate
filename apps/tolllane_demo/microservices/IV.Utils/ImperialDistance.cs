using System;

namespace IV.Utils {
    public class ImperialDistance {

        public static readonly ImperialDistance Inch = new ImperialDistance(1.0);
        public static readonly ImperialDistance Foot = new ImperialDistance(12.0);
        public static readonly ImperialDistance Yard = new ImperialDistance(36.0);
        public static readonly ImperialDistance Furlong = new ImperialDistance(7920.0);
        public static readonly ImperialDistance Mile = new ImperialDistance(63360.0);

        private readonly double _inches;

        public ImperialDistance(double inches) {
            _inches = inches;
        }

        public double ToInches() {
            return _inches;
        }

        public double ToFeet() {
            return _inches / Foot._inches;
        }

        public double ToYards() {
            return _inches / Yard._inches;
        }

        public double ToFurlongs()
        {
            return _inches / Furlong._inches;
        }

        public double ToMiles() {
            return _inches / Mile._inches;
        }

        public MetricDistance ToMetricDistance() {
            return new MetricDistance(_inches * 0.0254);
        }

        public override int GetHashCode() {
            return _inches.GetHashCode();
        }

        public override bool Equals(object obj) {
            var o = obj as ImperialDistance;
            if (o == null) return false;
            return _inches.Equals(o._inches);
        }

        public static bool operator ==(ImperialDistance a, ImperialDistance b) {
            // If both are null, or both are same instance, return true
            if (ReferenceEquals(a, b)) return true;

            // if either one or the other are null, return false
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;

            // compare
            return a._inches == b._inches;
        }

        public static bool operator !=(ImperialDistance a, ImperialDistance b) {
            return !(a == b);
        }

        public static ImperialDistance operator +(ImperialDistance a, ImperialDistance b) {
            if (a == null) throw new ArgumentNullException();
            if (b == null) throw new ArgumentNullException();
            return new ImperialDistance(a._inches + b._inches);
        }

        public static ImperialDistance operator -(ImperialDistance a, ImperialDistance b) {
            if (a == null) throw new ArgumentNullException();
            if (b == null) throw new ArgumentNullException();
            return new ImperialDistance(a._inches - b._inches);
        }

        public static ImperialDistance operator *(ImperialDistance a, ImperialDistance b) {
            if (a == null) throw new ArgumentNullException();
            if (b == null) throw new ArgumentNullException();
            return new ImperialDistance(a._inches * b._inches);
        }

        public static ImperialDistance operator /(ImperialDistance a, ImperialDistance b) {
            if (a == null) throw new ArgumentNullException();
            if (b == null) throw new ArgumentNullException();
            return new ImperialDistance(a._inches / b._inches);
        }
    }
}

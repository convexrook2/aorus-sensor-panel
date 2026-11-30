using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace SensorPanel;

// Original native landmark. The shipyard neck and antenna lie on the station's Z axis.
internal static class TychoStationModel
{
    private enum Finish { Plate, Steel, Charcoal, Blue, BluePanel, Oxide, Porthole, Window }

    internal static Model3DGroup Build()
    {
        var batch = Enum.GetValues<Finish>().ToDictionary(finish => finish, _ => new MeshGeometry3D());
        (double Radius, double Height)[] core =
        [
            (.034, -.646), (.33, -.646), (.45, -.595), (.60, -.522), (.73, -.393),
            (.81, -.307), (.82, -.248), (.82, -.072), (.82, .091), (.79, .183),
            (.73, .258), (.64, .336), (.51, .409), (.35, .460), (.21, .484), (.035, .484)
        ];
        for (int i = 0; i < 48; i++)
        {
            double angle = i * Math.Tau / 48;
            double end = angle + Math.Tau / 48;
            Sweep(angle, end, core, Finish.Charcoal, closeProfile: false);
            for (int row = 0; row < core.Length - 1; row++)
            {
                if (row is 6 or 7) continue;
                var (r0, h0) = core[row];
                var (r1, h1) = core[row + 1];
                double dr = r1 - r0, dz = h1 - h0, edge = Math.Sqrt(dr * dr + dz * dz);
                // Lift the plates along the local surface normal, including the flat polar decks.
                double radialLift = .004 * dz / edge, axialLift = -.004 * dr / edge;
                var skin = new[] { (r0 + .02 * dr + radialLift, h0 + .02 * dz + axialLift),
                    (r1 - .02 * dr + radialLift, h1 - .02 * dz + axialLift) };
                Finish finish = row < 6 ? (i / 3 + row) % 7 == 0 ? Finish.BluePanel : Finish.Blue
                    : (i / 3 + row) % 5 < 2 ? Finish.Steel : Finish.Plate;
                Sweep(angle + .0017, end - .0017, skin, finish, closeProfile: false);
            }

            bool bay = i % 8 == 2;
            Finish servicePanel = bay ? Finish.Charcoal : i % 9 < 7 ? Finish.Blue : Finish.BluePanel;
            double weld = -.069 + .022 * (i % 3);
            Sweep(angle + .003, end - .003, [(.828, -.248), (.828, weld - .002)], servicePanel, closeProfile: false);
            Sweep(angle + .003, end - .003, [(.828, weld + .002), (.828, .090)],
                !bay && i % 5 == 0 ? Finish.BluePanel : servicePanel, closeProfile: false);
            RadialBox(angle + .065, .828, -.226, .016, .090, .020, Finish.Steel);
            if (i % 4 == 0)
                RadialBox(angle + .119, .839, -.096, .030, .012, .25, Finish.Steel);
            if (bay)
            {
                RadialBox(angle + .065, .842, -.073, .033, .094, .23, Finish.Charcoal);
                RadialBox(angle + .028, .858, -.073, .020, .012, .226, Finish.Plate);
                RadialBox(angle + .102, .858, -.073, .020, .012, .226, Finish.Steel);
                for (int rail = 0; rail < 6; rail++)
                {
                    double z = -.166 + rail * .033;
                    RadialBox(angle + .064, .861, z, .012, .048, .010, Finish.Steel);
                    RadialBox(angle + .061, .869, z, .007, rail % 2 == 0 ? .031 : .020, .005, Finish.Window);
                }
            }
            else if (i % 6 is 0 or 1 or 4)
            {
                double railOffset = (i % 3) * .031;
                RadialBox(angle + .065, .834, -.161 + railOffset, .012, .060, .062, Finish.Charcoal);
                for (int row = 0; row < 4; row++)
                    RadialBox(angle + .058, .843, -.145 + railOffset - row * .013, .008, .022, .004, Finish.Window);
            }
        }

        BuildHabitat(.172, .999);
        Band(-.252, .80, .854, .039, Finish.Steel);
        Band(-.283, .795, .837, .022, Finish.Charcoal);
        Band(-.515, .52, .624, .031, Finish.Steel);
        Band(-.574, .39, .493, .024, Finish.Charcoal);
        Band(-.641, .033, .298, .037, Finish.Steel);
        Band(-.682, .021, .133, .052, Finish.Charcoal);
        Band(-.766, .017, .079, .124, Finish.Steel);
        Band(-.896, .013, .058, .148, Finish.Steel);
        Band(-1.028, .009, .033, .121, Finish.Plate);
        Beam(new(0, 0, -1.08), new(0, 0, -1.255), .012, Finish.Steel);
        for (int i = 0; i < 3; i++)
        {
            double a = i * Math.Tau / 3;
            Beam(Polar(a, .12, -.69), Polar(a, .040, -.99), .011, Finish.Steel);
            Beam(Polar(a, .029, -.90), Polar(a, .075, -1.12), .009, Finish.Charcoal);
        }

        Band(.486, .041, .206, .044, Finish.Steel);
        Band(.548, .029, .112, .092, Finish.Charcoal);
        Band(.752, .023, .070, .369, Finish.Steel);
        Band(.884, .061, .086, .035, Finish.Plate);
        for (int i = 0; i < 3; i++)
        {
            double a = .30 + i * Math.Tau / 3;
            Beam(Polar(a, .44, .436), Polar(a, .073, .829), .024, Finish.Oxide);
            Beam(Polar(a + .091, .413, .447), Polar(a, .070, .797), .011, Finish.Charcoal);
        }

        // Machinery hangs from an open frame spanning the top of the raised neck.
        Truss(new(-.415, 0, .991), new(.425, 0, .991), .156, 8);
        for (int side = -1; side <= 1; side += 2)
        {
            double radius = side < 0 ? .30 : .26;
            double a = side < 0 ? Math.PI : 0;
            RadialBox(a, radius, 1.032, .159, .123, .117, Finish.Charcoal);
            RadialBox(a, radius, 1.110, .115, .108, .080, Finish.Steel);
            Truss(new(side * .410, 0, .962), new(side * .414, 0, 1.132), .122, 3);
            Truss(new(side * .183, 0, 1.084), new(side * .414, 0, 1.139), .117, 3);
            for (int bank = 0; bank < 4; bank++)
            {
                double x = side * (radius - .055 + bank * .036);
                Box(new(x, .073, 1.056), new(.012, 0, 0), new(0, .019, 0), new(0, 0, .047), Finish.Plate);
                Box(new(x, .095, 1.044), new(.006, 0, 0), new(0, .006, 0), new(0, 0, .009), Finish.Window);
            }
        }

        var result = new Model3DGroup();
        foreach (var (finish, mesh) in batch)
        {
            Color color = finish switch
            {
                Finish.Plate => Color.FromRgb(136, 148, 156),
                Finish.Steel => Color.FromRgb(78, 95, 111),
                Finish.Charcoal => Color.FromRgb(27, 36, 44),
                Finish.Blue => Color.FromRgb(42, 64, 89),
                Finish.BluePanel => Color.FromRgb(51, 76, 99),
                Finish.Oxide => Color.FromRgb(123, 65, 61),
                Finish.Porthole => Color.FromRgb(111, 218, 220),
                _ => Color.FromRgb(255, 213, 155)
            };
            double emission = finish is Finish.Window or Finish.Porthole ? .78 : finish == Finish.Charcoal ? .10 : .17;
            var material = new MaterialGroup();
            material.Children.Add(new DiffuseMaterial(new SolidColorBrush(color)));
            material.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromRgb(
                (byte)(color.R * emission), (byte)(color.G * emission), (byte)(color.B * emission)))));
            result.Children.Add(new GeometryModel3D(mesh, material) { BackMaterial = material });
        }
        result.Freeze();
        return result;

        void BuildHabitat(double z, double radius)
        {
            const double inner = .770;
            (double Radius, double Height)[] profile =
            [
                (inner, z - .106), (radius - .061, z - .106), (radius - .010, z - .073),
                (radius, z - .045), (radius, z + .055), (radius - .021, z + .084),
                (radius - .080, z + .122), (inner, z + .122)
            ];
            Band(z, inner + .009, radius - .042, .163, Finish.Charcoal);
            for (int i = 0; i < 72; i++)
            {
                double a = i * Math.Tau / 72, end = a + Math.Tau / 72;
                Sweep(a + .0026, end - .0026, profile, i % 12 is >= 6 and <= 10 ? Finish.Steel : Finish.Plate);
                Sweep(a + .007, end - .007, [(radius + .005, z - .025), (radius + .005, z + .030)], Finish.Charcoal, closeProfile: false);
                if (i % 9 is not (2 or 3 or 4 or 7)) continue;
                RadialBox(a + .043, radius + .007, z - .004, .012, .067, .025, Finish.Steel);
                for (int j = 0; j < 3; j++)
                    RadialBox(a + .017 + j * .026, radius + .016, z - .004, .006, .011, .006, i % 9 == 7 ? Finish.Porthole : Finish.Window);
                RadialBox(a + .044, radius - .091, z - .112, .015, .033, .008, Finish.Window);
            }
            // A paired maintenance rail runs beneath the main docking belt.
            Band(z - .120, radius - .115, radius - .055, .021, Finish.Charcoal);
            Band(z - .139, radius - .110, radius - .069, .012, Finish.Steel);

            double[] docks = [.25, 1.29, 2.66, 3.42, 4.50, 5.52];
            for (int i = 0; i < docks.Length; i++)
            {
                double a = docks[i];
                double reach = i % 2 == 0 ? .154 : .114;
                RadialBox(a, radius + .006, z + .026, .125, .184, .133, Finish.Charcoal);
                RadialBox(a, radius + .065, z - .034, .103, .175, .033, Finish.Steel);
                RadialBox(a, radius + .053, z + .095, .094, .166, .029, Finish.Plate);
                for (int side = -1; side <= 1; side += 2)
                {
                    double edge = a + side * .067;
                    RadialBox(edge, radius + .065, z + .034, .098, .022, .092, Finish.Plate);
                    Beam(Polar(edge, radius + .046, z + .067), Polar(edge, radius + reach, z + .125), .014, Finish.Steel);
                    RadialBox(edge, radius + reach, z + .126, .024, .022, .020, Finish.Charcoal);
                    RadialBox(edge, radius + reach + .013, z + .126, .007, .014, .010, Finish.Porthole);
                }
                RadialBox(a, radius + .117, z - .028, .012, .042, .008, Finish.Window);
                Beam(Polar(a - .034, radius - .028, z - .107),
                    Polar(a - .048, radius + .068, z - .179), .015, Finish.Steel);
            }
        }

        void Band(double z, double inner, double outer, double height, Finish finish, double phase = 0)
        {
            (double, double)[] profile = [(inner, z - height / 2), (outer, z - height / 2),
                (outer, z + height / 2), (inner, z + height / 2)];
            for (int i = 0; i < 48; i++)
                Sweep(phase + i * Math.Tau / 48, phase + (i + 1) * Math.Tau / 48, profile, finish);
        }

        void Sweep(double start, double end, (double Radius, double Height)[] profile, Finish finish, bool closeProfile = true)
        {
            int count = closeProfile ? profile.Length : profile.Length - 1;
            for (int i = 0; i < count; i++)
            {
                var a = profile[i];
                var b = profile[(i + 1) % profile.Length];
                Quad(finish, Polar(start, a.Radius, a.Height), Polar(end, a.Radius, a.Height),
                    Polar(end, b.Radius, b.Height), Polar(start, b.Radius, b.Height));
            }
        }

        void RadialBox(double angle, double radius, double z, double depth, double width, double height, Finish finish)
        {
            var radial = new Vector3D(Math.Cos(angle), Math.Sin(angle), 0);
            Box(Polar(angle, radius, z), radial * (depth / 2), new Vector3D(-radial.Y, radial.X, 0) * (width / 2),
                new(0, 0, height / 2), finish);
        }

        void Truss(Point3D from, Point3D to, double width, int bays)
        {
            var delta = to - from;
            var across = new Vector3D(0, width / 2, 0);
            var rise = Vector3D.CrossProduct(Unit(delta), new(0, 1, 0)) * (width / 2);
            Vector3D[] corners = [across + rise, across - rise, -across - rise, -across + rise];
            foreach (var offset in corners) Beam(from + offset, to + offset, .009, Finish.Oxide);
            for (int i = 0; i <= bays; i++)
            {
                var at = from + delta * ((double)i / bays);
                for (int side = 0; side < corners.Length; side++)
                {
                    var a = corners[side];
                    var b = corners[(side + 1) % corners.Length];
                    Beam(at + a, at + b, .007, Finish.Steel);
                    if (i < bays) Beam(at + (i % 2 == 0 ? a : b), at + delta / bays + (i % 2 == 0 ? b : a), .007, Finish.Oxide);
                }
            }
        }

        void Beam(Point3D a, Point3D b, double thickness, Finish finish)
        {
            var length = b - a;
            var axis = Unit(length);
            var side = Unit(Vector3D.CrossProduct(axis, Math.Abs(axis.Z) > .9 ? new(0, 1, 0) : new(0, 0, 1))) * (thickness / 2);
            Box(a + length / 2, length / 2, side, Vector3D.CrossProduct(axis, side), finish);
        }

        void Box(Point3D center, Vector3D x, Vector3D y, Vector3D z, Finish finish)
        {
            Point3D a = center - x - y - z, b = center + x - y - z, c = center + x + y - z, d = center - x + y - z;
            Point3D e = a + 2 * z, f = b + 2 * z, g = c + 2 * z, h = d + 2 * z;
            Quad(finish, a, d, c, b); Quad(finish, e, f, g, h); Quad(finish, a, b, f, e);
            Quad(finish, b, c, g, f); Quad(finish, c, d, h, g); Quad(finish, d, a, e, h);
        }

        void Quad(Finish finish, Point3D a, Point3D b, Point3D c, Point3D d)
        {
            var mesh = batch[finish];
            int first = mesh.Positions.Count;
            var normal = Unit(Vector3D.CrossProduct(b - a, d - a));
            mesh.Positions.Add(a); mesh.Positions.Add(b); mesh.Positions.Add(c); mesh.Positions.Add(d);
            for (int i = 0; i < 4; i++) mesh.Normals.Add(normal);
            mesh.TriangleIndices.Add(first); mesh.TriangleIndices.Add(first + 1); mesh.TriangleIndices.Add(first + 2);
            mesh.TriangleIndices.Add(first); mesh.TriangleIndices.Add(first + 2); mesh.TriangleIndices.Add(first + 3);
        }
    }

    private static Point3D Polar(double angle, double radius, double z) =>
        new(Math.Cos(angle) * radius, Math.Sin(angle) * radius, z);

    private static Vector3D Unit(Vector3D vector)
    {
        vector.Normalize();
        return vector;
    }
}

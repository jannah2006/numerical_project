using System;
using AngouriMath;

namespace NewtonRaphsonDynamic
{
    class Function
    {
        public Entity F { get; private set; }
        public Entity DF { get; private set; }

        public Function(string formula)
        {
            if (string.IsNullOrWhiteSpace(formula))
                throw new ArgumentException("Function cannot be empty.");

            try
            {
                F = MathS.FromString(formula) ?? throw new ArgumentException("Invalid function formula.");
                DF = F.Differentiate("x").Simplify();
            }
            catch
            {
                throw new ArgumentException("Invalid function formula.");
            }
        }
        public double Eval(double x)
        {
            return (double)F.Substitute("x", x).EvalNumerical();
        }
        public double EvalDerivative(double x)
        {
            return (double)DF.Substitute("x", x).EvalNumerical();
        }
    }

    class NewtonRaphsonSolver
    {
        private readonly Function function;

        public NewtonRaphsonSolver(Function func)
        {
            function = func ?? throw new ArgumentNullException(nameof(func));
        }

        public double Solve(double x0, double tol, int maxIter)
        {
            double xi = x0;

            Console.WriteLine("\nIter\tXi\t\tf(Xi)\t\tf'(Xi)\t\tXi+1\t\tError");

            for (int i = 0; i < maxIter; i++)
            {
                double fxi = function.Eval(xi);
                double dfxi = function.EvalDerivative(xi);

                if (dfxi == 0)
                    throw new Exception("Derivative is zero. Cannot continue.");

                double x_next = xi - fxi / dfxi;
                double error = Math.Abs(x_next - xi);

                Console.WriteLine($"{i}\t{xi:F6}\t{fxi:F6}\t{dfxi:F6}\t{x_next:F6}\t{error:F6}");

                if (error < tol)
                    return x_next;

                xi = x_next;
            }

            throw new Exception("Maximum iterations reached without convergence.");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("<<< Newton Raphson Method >>>");


            Console.Write("Enter your function f(x) = ");
            string formula = Console.ReadLine();

            Function func;
            try
            {
                func = new Function(formula);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return;
            }


            Console.Write("Enter initial guess x0: ");
            if (!double.TryParse(Console.ReadLine(), out double x0))
            {
                Console.WriteLine("Invalid input for x0.");
                return;
            }
            Console.Write("Enter tolerance: ");
            if (!double.TryParse(Console.ReadLine(), out double tol))
            {
                Console.WriteLine("Invalid input for tolerance.");
                return;
            }
            Console.Write("Enter max iterations: ");
            if (!int.TryParse(Console.ReadLine(), out int maxIter))
            {
                Console.WriteLine("Invalid input for max iterations.");
                return;
            }

            var solver = new NewtonRaphsonSolver(func);

            try
            {
                double root = solver.Solve(x0, tol, maxIter);
                Console.WriteLine($"\nRoot found = {root:F6}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n" + ex.Message);
            }
        }
    }
}
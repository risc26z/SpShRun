using SpiceSharp.Algebra;
using SpiceSharp.Algebra.Solve;
using SpiceSharp.Simulations;
using System.Numerics;

namespace SpShRun;

class RunTest
{

    public RunTest()
    {
        
    }

    public void Run()
    {
        //RunTestFile("matx.mat");
        //RunTestFile("mna6.mat");
        //RunTestFile("mat0.mat");
        //RunTestFile("mat1.mat");
        //RunTestFile("mat2.mat");
        //RunTestFile("mat3.mat");
        //RunTestFile("rlx5355adc.tr.mat");
        //RunTestFile("rlxDigFi.dc.mat");
        //RunTestFile("rlxTImem.dc.mat");
        //RunTestFile("rlxRing.tr.mat");
        //RunTestFile("sptrMondo.tr.mat");
        RunTestFile("cmat1.mat");
    }

    public void RunTestFile(string name)
    {
        const string basePath = "../sparse1.4b/matrices/";
        var filepath = Path.Combine(basePath, name);
        Console.WriteLine($"Loading {filepath}");

        var reader = new MatrixReader(filepath);

        if (reader.IsReal) {
            // Order and factor
            var solver = reader.Solver;
            ModifiedNodalAnalysisHelper<double>.Magnitude = Math.Abs;
            solver.Precondition((matrix, vector) => ModifiedNodalAnalysisHelper<double>.PreorderModifiedNodalAnalysis(matrix, matrix.Size));
            var x = solver.OrderAndFactor();
            if (x != solver.Size)
            {
                throw new Exception();
            }

            // Solve
            IVector<double> solution = new DenseVector<double>(solver.Size);
            solver.ForwardSubstitute(solution);
            solver.BackwardSubstitute(solution);

            CheckRealResult(solver, solution, filepath + ".sol");
        } 
        else
        {
            // Order and factor
            var solver = reader.ComplexSolver;
            //ModifiedNodalAnalysisHelper<double>.Magnitude = Math.Abs;
            //solver.Precondition((matrix, vector) => ModifiedNodalAnalysisHelper<double>.PreorderModifiedNodalAnalysis(matrix, matrix.Size));
            var x = solver.OrderAndFactor();
            if (x != solver.Size)
            {
                throw new Exception();
            }

            // Solve
            IVector<Complex> solution = new DenseVector<Complex>(solver.Size);
            solver.ForwardSubstitute(solution);
            solver.BackwardSubstitute(solution);

            CheckComplexResult(solver, solution, filepath + ".sol");
        }
    }

    private void CheckRealResult(SparseRealSolver solver, IVector<double> solution, string expectedSolName)
    {
        var lines = File.ReadAllLines(expectedSolName);
        var maxDiff = 1e-3;

        for (int i = 1; i <= solver.Size; i++)
        {
            var expSol = double.Parse(lines[i - 1]);
            var diff = Math.Abs(solution[i] - expSol);

            Console.Error.WriteLine($"[{i}]: {solution[i]}");
            if (diff > maxDiff) 
            {
                Console.WriteLine($"DIFFERENCE at index {i} : {solution[i]} (expected {expSol})");
            }
        }
    }
    
    private void CheckComplexResult(SparseComplexSolver solver, IVector<Complex> solution, string expectedSolName)
    {
        // TODO
    }

}

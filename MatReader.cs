using System.Collections;
using System.Diagnostics;
using System.Numerics;
using System.Text.RegularExpressions;
using SpiceSharp.Algebra;
using SpiceSharp.Algebra.Solve;

namespace SpShRun;

class MatrixReader
{
    int state;
    bool isReal;
    uint matSize;
    SparseRealSolver realSolver;
    SparseComplexSolver complexSolver;
    
    public SparseRealSolver Solver => realSolver;
    public SparseComplexSolver ComplexSolver => complexSolver;
    public bool IsReal => isReal;
    
    public MatrixReader(string filepath)
    {
        state = 0;
        isReal = false;
        matSize = 0;
        realSolver = new SparseRealSolver();
        complexSolver = new SparseComplexSolver();

        Read(filepath);       
    }

    private void Read(string filepath)
    {
        using (var reader = new StreamReader(filepath))
        {
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                if (line == null)
                {
                    break;
                }

                line = line.Trim();

                switch (state)
                {
                case 0:
                    // title line: ignore
                    state++;
                    break;
                case 1:
                    // size and type
                    var m = Regex.Match(line, @"^(\d+)\s+([^\s]+)$");
                    if (m.Success)
                    {
                        matSize = uint.Parse(m.Groups[1].ValueSpan);
                        isReal = "real" == m.Groups[2].Value;
                        var strType = isReal ? "real" : "complex";
                        Console.Error.WriteLine($"Matrix is {matSize} and {strType}");
                    }
                    state++;
                    break;
                case 2:
                    if (isReal)
                    {
                        if (!TryParseRealMatValue(line))
                        {
                            ParseRealVecValue(line);
                            state++;
                        }
                    }
                    else
                    {
                        if (!TryParseComplexMatValue(line))
                        {
                            ParseComplexVecValue(line);
                            state++;
                        }
                    }
                    break;
                default:
                    if (isReal)
                    {
                        ParseRealVecValue(line);
                    }
                    else
                    {
                        ParseComplexVecValue(line);
                    }
                    state++;
                    break;
                }
            }
        }
    }

    private bool TryParseRealMatValue(string line)
    {
        // format: col row value
        var m = Regex.Match(line, @"^(\d+)\s+(\d+)\s+([^\s]+)$");
        if (m.Success)
        {
            var col = uint.Parse(m.Groups[1].ValueSpan);
            var row = uint.Parse(m.Groups[2].ValueSpan);
            var value = double.Parse(m.Groups[3].ValueSpan);
            
            realSolver.GetElement(new MatrixLocation((int) row, (int) col)).Value = value;
            //Console.Error.WriteLine($"M {col} {row} {value}");
            return true;
        } 
        else
        {
            return false;
        }
    }

    private void ParseRealVecValue(string line)
    {
        var value = double.Parse(line);
        var index = state - 1;

        realSolver.GetElement(index).Value = value;
        //Console.Error.WriteLine($"V {index} = {value}");
    }

    private bool TryParseComplexMatValue(string line)
    {
        // format: col row realvalue imagvalue
        var m = Regex.Match(line, @"^(\d+)\s+(\d+)\s+([^\s]+)\s+([^\s]+)$");
        if (m.Success)
        {
            var col = uint.Parse(m.Groups[1].ValueSpan);
            var row = uint.Parse(m.Groups[2].ValueSpan);
            var realValue = double.Parse(m.Groups[3].ValueSpan);
            var imagValue = double.Parse(m.Groups[4].ValueSpan);
            var value = new Complex(realValue, imagValue);
            
            complexSolver.GetElement(new MatrixLocation((int) row, (int) col)).Value = value;
            //Console.Error.WriteLine($"M {col} {row} {value}");
            return true;
        } 
        else
        {
            return false;
        }
    }

    private void ParseComplexVecValue(string line)
    {
        // format: realvalue imagvalue
        var m = Regex.Match(line, @"^([^\s]+)\s+([^\s]+)$");
        if (m.Success)
        {
            var realValue = double.Parse(m.Groups[1].ValueSpan);
            var imagValue = double.Parse(m.Groups[2].ValueSpan);
            var value = new Complex(realValue, imagValue);
            var index = state - 1;
            complexSolver.GetElement(index).Value = value;
            //Console.Error.WriteLine($"V {index} = {value}");
        } 
        else if (line != "")
        {
            // something is wrong here!
            Console.Error.WriteLine($"ERR |{line}|");
            Debug.Assert(false);
        }
    }

}
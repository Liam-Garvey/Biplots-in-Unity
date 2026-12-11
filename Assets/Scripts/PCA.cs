using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
public class PCA
{
    public double[][] finalData { get; private set; }
    public string[][] clinicalData { get; private set; }
    public string[] geneList { get; private set; }
    public string[] patientIDList { get; private set; }
    public int[] patientStatusList { get; private set; }
    public double averageValue { get; private set; }
    private double[][] eigenVectors;
    private double[] eigenValues;
    private double[][] covariantMatrix;
    public PCA(string geneName, string clinicalName)
    {
        string geneFile = "Assets/Data/" + geneName;
        string clinicalFile = "Assets/Data/" + clinicalName;
        double[][] originalData = LoadandSortData(geneFile);
        TrimClinicalData(clinicalFile);
        //FindAverage(originalData);
        double[][] standardizedData = StandardizeData(originalData);
        covariantMatrix = CovariantMatrix(standardizedData);
        //
        Eigen(covariantMatrix, out eigenValues, out eigenVectors);
        //
        eigenVectors = SortEigenVectors(eigenValues, eigenVectors);
        Array.Sort(eigenValues, new Comparison<double>((i1, i2) => i2.CompareTo(i1)));
        finalData = MatrixProduct(standardizedData, eigenVectors);
    }
    private void TrimClinicalData(string filePath)
    {
        int rowNo = 0;
        StreamReader fileReader = new StreamReader(filePath);
        fileReader.ReadLine();
        while (!fileReader.EndOfStream)
        {
            string[] lineColumns = fileReader.ReadLine().Split(',');
            string[] firstHalf = lineColumns[1..3];
            string[] secondHalf = lineColumns[4..11];
            lineColumns = firstHalf.Concat(secondHalf).ToArray();
            clinicalData[rowNo] = lineColumns;
            ++rowNo;
        }
    }
    private double[][] LoadandSortData(string filePath)
    {
        int rowNo = 0, usableColumnsNo = 0;
        StreamReader fileReader = new StreamReader(filePath);
        usableColumnsNo = fileReader.ReadLine().Split(',').Length - 2;
        while (!fileReader.EndOfStream)
        {
            fileReader.ReadLine();
            ++rowNo;
        }
        fileReader.Close();
        double[][] readData = CreateMatrix(rowNo, usableColumnsNo);
        patientIDList = new string[rowNo]; patientStatusList = new int[rowNo];
        clinicalData = new string[rowNo][];
        rowNo = 0;
        fileReader = new StreamReader(filePath);
        geneList = fileReader.ReadLine().Split(','); //removes the top line in the data
        geneList = geneList[2..geneList.Length]; //removes the patient id and os status headings, leaving only gene names
        while (!fileReader.EndOfStream)
        {
            string[] lineColumns = fileReader.ReadLine().Split(',');
            patientIDList[rowNo] = lineColumns[0];
            patientStatusList[rowNo] = Convert.ToInt32(lineColumns[1]);
            for (int col = 0; col < usableColumnsNo; ++col)
            {
                readData[rowNo][col] = Convert.ToDouble(lineColumns[col + 2]);
            }
            ++rowNo;
        }
        fileReader.Close();
        return readData;
    }
    private double[][] StandardizeData(double[][] data)
    {
        int rows = data.Length, cols = data[0].Length;
        double[][] standardizedData = CreateMatrix(rows, cols);
        double[] columnMeans = new double[cols]; double[] columnStdevs = new double[cols];
        for (int col = 0; col < cols; ++col)
        {
            double meansSum = 0, stdevsSum = 0;
            for (int row = 0; row < rows; ++row) { meansSum += data[row][col]; }
            columnMeans[col] = meansSum / rows;
            for (int row = 0; row < rows; ++row) { stdevsSum += Math.Pow((data[row][col] - columnMeans[col]), 2); }
            columnStdevs[col] = Math.Sqrt(stdevsSum / (rows)); 
            for (int row = 0; row < rows; ++row) { standardizedData[row][col] = (data[row][col] - columnMeans[col]) / columnStdevs[col]; }
        }
        return standardizedData;
    }
    private double[][] CovariantMatrix(double[][] data)
    {
        data = TransposeMatrix(data); //transposed as columns are variables
        int rows = data.Length;
        double[][] covariantMatrix = CreateMatrix(rows, rows);
        for (int row = 0; row < rows; ++row)
        {
            for (int col = 0; col <= row; ++col)
            {
                covariantMatrix[row][col] = FindCovariance(data[row], data[col]);
                covariantMatrix[col][row] = covariantMatrix[row][col];
            }
        }
        return covariantMatrix;
    }
    private double FindCovariance(double[] vector1, double[] vector2)
    {
        int vectorSize = vector1.Length;
        double vector1Sum = 0, vector2Sum = 0, covarianceSum = 0;
        for (int col = 0; col < vectorSize; ++col)
        {
            vector1Sum += vector1[col];
            vector2Sum += vector2[col];
        }
        double vector1Mean = vector1Sum / vectorSize;
        double vector2Mean = vector2Sum / vectorSize;
        for (int col = 0; col < vectorSize; ++col) { covarianceSum += (vector1[col] - vector1Mean) * (vector2[col] - vector2Mean); }
        return (covarianceSum / (vectorSize));
    }
    private double[][] SortEigenVectors(double[] eigenValues, double[][] eigenVectors)
    {
        int columns = eigenValues.Length, rows = eigenVectors.Length;
        int[] sortedPositions = new int[columns];
        for (int col = 0; col < columns; ++col) { sortedPositions[col] = col; }
        Array.Sort(eigenValues, sortedPositions);
        Array.Reverse(sortedPositions);
        double[][] sortedEigenVectors = CreateMatrix(rows, columns);
        for (int row = 0; row < rows; ++row)
        {
            for (int col = 0; col < columns; ++col) { sortedEigenVectors[row][col] = eigenVectors[row][sortedPositions[col]]; }
        }
        return sortedEigenVectors;
    }
    private double[][] MatrixProduct(double[][] matrix1, double[][] matrix2)
    {
        int mat1Rows = matrix1.Length, mat1Cols = matrix1[0].Length;
        int mat2Rows = matrix2.Length, mat2Cols = matrix2[0].Length;
        double[][] transformedData = CreateMatrix(mat1Rows, mat2Cols);
        for (int row = 0; row < mat1Rows; ++row)
        {
            for (int col = 0; col < mat2Cols; ++col)
            {
                for (int pos = 0; pos < mat1Cols; ++pos)
                {
                    transformedData[row][col] += matrix1[row][pos] * matrix2[pos][col];
                }
            }
        }
        return transformedData;
    }
    private double[][] CreateMatrix(int rows, int cols)
    {
        double[][] newMatrix = new double[rows][];
        for (int i = 0; i < rows; ++i) { newMatrix[i] = new double[cols]; }
        return newMatrix;
    }
    private double[][] TransposeMatrix(double[][] data)
    {
        int newCols = data.Length, newRows = data[0].Length;
        double[][] newMatrix = CreateMatrix(newRows, newCols);
        for (int col = 0; col < newCols; ++col)
        {
            for (int row = 0; row < newRows; ++row) { newMatrix[row][col] = data[col][row]; }
        }
        return newMatrix;
    }
    public double[][] GetEigenvectors()
    {
        return this.eigenVectors;
    }
    public double[] GetEigenvalues()
    {
        return this.eigenValues;
    }
    private void FindAverage(double[][] originalData)
    {
        double sum = 0;
        int number = 0;
        for (int row = 0; row < originalData.Length; ++row)
        {
            for (int col = 0; col < originalData[row].Length; ++col)
            {
                sum += originalData[row][col];
                ++number;
            }
        }
        averageValue = sum / number;
    }
    // ------------------------------------------------------
    void Eigen(double[][] A, out double[] eval, out double[][] evec)
    {
        // Jacobi algorithm based on GSL implementation
        // assumes A is square symmetric
        // OK because being applied to a covariance matrix
        int m = A.Length; int n = A[0].Length;
        // if m != n throw an exception
        int maxRot = 100 * m * m;  // heuristic
        double redSum = 0.0;
        eval = new double[m];
        evec = IdentityMatrix(m);
        for (int i = 0; i < maxRot; ++i)
        {
            double nrm = Normalize(A);
            if (nrm == 0.0)  // mildly risky
                break;
            for (int p = 0; p < n; ++p)
            {
                for (int q = p + 1; q < n; ++q)
                {
                    double c; double s;
                    redSum += Symschur2(A, p, q, out c, out s);
                    // Compute A := J^T A J 
                    Apply_Jacobi_L(A, p, q, c, s);
                    Apply_Jacobi_R(A, p, q, c, s);
                    // Compute V := V J 
                    Apply_Jacobi_R(evec, p, q, c, s);
                }
            }
        }
        // nrot = i;
        for (int p = 0; p < n; ++p)
        {
            double ep = A[p][p];
            eval[p] = ep;
        }
    }
    private double[][] IdentityMatrix(int size)
    {
        double[][] identityMatrix = CreateMatrix(size, size);
        for (int position = 0; position < size; ++position)
            identityMatrix[position][position] = 1.0;
        return identityMatrix;
    }
    double Normalize(double[][] A)
    {
        int m = A.Length; int n = A[0].Length;
        double scale = 0.0;
        double ssq = 1.0;
        for (int i = 0; i < m; ++i)
        {
            for (int j = 0; j < n; j++)
            {
                double Aij = A[i][j];
                // compute norm of off-diagonal elements
                if (i == j) continue;
                if (Aij != 0.0)
                {
                    double ax = Math.Abs(Aij);
                    if (scale < ax)
                    {
                        ssq = 1.0 + ssq * (scale / ax) * (scale / ax);
                        scale = ax;
                    }
                    else { ssq += (ax / scale) * (ax / scale); }
                }
            } // j
        } // i
        double sum = scale * Math.Sqrt(ssq);
        return sum;
    }
    double Symschur2(double[][] A, int p, int q, out double c, out double s)
    {
        // Symmetric Schur decomposition 2x2 matrix
        double Apq = A[p][q];
        if (Apq != 0.0)
        {
            double App = A[p][p];
            double Aqq = A[q][q];
            double tau = (Aqq - App) / (2.0 * Apq);
            double t, c1;
            if (tau >= 0.0) { t = 1.0 / (tau + Hypot(1.0, tau)); }
            else { t = -1.0 / (-tau + Hypot(1.0, tau)); }
            c1 = 1.0 / Hypot(1.0, t);
            c = c1; s = t * c1;
        }
        else { c = 1.0; s = 0.0; } // Apq == 0.0
        return Math.Abs(Apq);
    }
    double Hypot(double x, double y)
    {
        // wacky sqrt(x^2 + y^2)
        double xabs = Math.Abs(x);
        double yabs = Math.Abs(y);
        double min, max;
        if (xabs < yabs) { min = xabs; max = yabs; }
        else { min = yabs; max = xabs; }
        if (min == 0) { return max; }
        double u = min / max;
        return max * Math.Sqrt(1 + u * u);
    }
    void Apply_Jacobi_L(double[][] A, int p, int q, double c, double s)
    {
        int n = A[0].Length;
        // Apply rotation to matrix A,  A' = J^T A 
        for (int j = 0; j < n; ++j)
        {
            double Apj = A[p][j];
            double Aqj = A[q][j];
            A[p][j] = Apj * c - Aqj * s;
            A[q][j] = Apj * s + Aqj * c;
        }
    }
    void Apply_Jacobi_R(double[][] A, int p, int q, double c, double s)
    {
        int m = A.Length;
        // Apply rotation to matrix A,  A' = A J 
        for (int i = 0; i < m; ++i)
        {
            double Aip = A[i][p];
            double Aiq = A[i][q];
            A[i][p] = Aip * c - Aiq * s;
            A[i][q] = Aip * s + Aiq * c;
        }
    }
    // ------------------------------------------------------
}
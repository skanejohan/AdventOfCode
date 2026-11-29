using AocLib.AocUtil;

namespace AocLib.AocIO;

public interface IFile
{
    IEnumerable<Result<string>> ReadLines();
}

public static class File
{
    public static IFile CreateFile(string path)
    {
        return new FileImpl(path);
    }
}

internal class FileImpl(string path) : IFile
{
    public IEnumerable<Result<string>> ReadLines()
    {
        var reader = CreateStreamReader(path);
        if (!reader.IsSuccess)
        {
            yield return Result<string>.Fail(reader.Error!);
            yield break;
        }

        while (true)
        {
            var line = ReadLine(reader.Value!);
            if (line.IsSuccess)
            {
                yield return line;
            }
            else if (line.Error == EOF)
            {
                yield break;
            }
            else
            {
                yield return line;
                break;
            }
        }
        reader.Value!.Dispose();

        static Result<StreamReader> CreateStreamReader(string path)
        {
            try
            {
                var reader = new StreamReader(path);
                return Result<StreamReader>.Ok(reader);
            }
            catch (Exception ex)
            {
                return Result<StreamReader>.Fail(ex.Message);
            }
        }

        static Result<string> ReadLine(StreamReader reader)
        {
            try
            {
                var line = reader.ReadLine();
                if (line != null)
                {
                    return Result<string>.Ok(line);
                }
                else
                {
                    return Result<string>.Fail(EOF);
                }
            }
            catch (Exception ex)
            {
                return Result<string>.Fail(ex.Message);
            }
        }
    }

    private const string EOF = "0d1616d4-62c6-4df5-a9a1-68565488007d";
}

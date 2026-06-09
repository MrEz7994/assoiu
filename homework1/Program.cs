while (true)
{
    var str1 = Console.ReadLine();
    if (str1 is null)
    {
        break;
    }

    if (str1 == "exit")
    {
        break;
    }

    var str2 = Console.ReadLine();
    if (str2 is null)
    {
        break;
    }

    Console.WriteLine(Distance(str1, str2));
}

static int Distance(string str1Param, string str2Param)
{
    if (str1Param == null || str2Param == null)
    {
        return -1;
    }

    var str1Len = str1Param.Length;
    var str2Len = str2Param.Length;

    if (str1Len == 0 && str2Len == 0)
    {
        return 0;
    }

    if (str1Len == 0)
    {
        return str2Len;
    }

    if (str2Len == 0)
    {
        return str1Len;
    }

    var str1 = str1Param.ToUpper();
    var str2 = str2Param.ToUpper();

    var matrix = new int[str1Len + 1, str2Len + 1];

    for (var i = 0; i <= str1Len; i++)
    {
        matrix[i, 0] = i;
    }

    for (var j = 0; j <= str2Len; j++)
    {
        matrix[0, j] = j;
    }

    for (var i = 1; i <= str1Len; i++)
    {
        for (var j = 1; j <= str2Len; j++)
        {
            var symbEqual = str1.Substring(i - 1, 1) == str2.Substring(j - 1, 1) ? 0 : 1;
            var ins = matrix[i, j - 1] + 1;
            var del = matrix[i - 1, j] + 1;
            var subst = matrix[i - 1, j - 1] + symbEqual;

            matrix[i, j] = Math.Min(Math.Min(ins, del), subst);

            if (i > 1 &&
                j > 1 &&
                str1.Substring(i - 1, 1) == str2.Substring(j - 2, 1) &&
                str1.Substring(i - 2, 1) == str2.Substring(j - 1, 1))
            {
                matrix[i, j] = Math.Min(matrix[i, j], matrix[i - 2, j - 2] + symbEqual);
            }
        }
    }

    return matrix[str1Len, str2Len];
}

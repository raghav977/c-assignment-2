namespace task6;

using System;

class FormatWala
{
    public String passwordStrength(string pass)
    {
        int length = pass.Length;
        if (length < 6)
        {
            throw new FormatException("Password must be atleast 6 characters");
        }
        return "Password satisfied the requirement";
    }
}
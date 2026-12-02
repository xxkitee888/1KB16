using System;

public class User
{
    public string Login {  get; set; }
    private int Password 

    public User(string login)
    {
        Login = login;
    }
    public int Password
    {
        get => Password;
        set
        {
            if(value == "")
                Console.WriteLine("Ошибка");          
            else
            {
                password = value;
                Console.WriteLine("Password corrected")
            }
        }
    }
    public bool CheckPassword(string input)
    {
        return input == Password;
    }

}


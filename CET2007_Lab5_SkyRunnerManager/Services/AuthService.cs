using System;
using System.Collections.Generic;

/// <summary>
/// Sign up, log in and profile changes. Stores users in users.json.
/// </summary>
public class AuthService
{
    private List<User> users;
    private JsonRepository<User> repository;

    public AuthService(JsonRepository<User> repository)
    {
        this.repository = repository;
        users = repository.Load();
    }

    public bool HasUsers
    {
        get { return users.Count > 0; }
    }

    public User FindUser(string username)
    {
        foreach (User u in users)
        {
            if (u.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                return u;
        }
        return null;
    }

    // ------------------------------------------------------------ Task 2
    /// <summary>
    /// Creates a new account. The first account becomes Admin; every other account is Staff.
    /// </summary>
    public User SignUp(string username, string displayName, string email, string password)
    {
        if (FindUser(username) != null)
            return null;

        string salt = PasswordHasher.CreateSalt();
        string hash = PasswordHasher.Hash(password, salt);

        User newUser = new User
        {
            Username = username,
            DisplayName = displayName,
            Email = email,
            Role = users.Count == 0 ? "Admin" : "Staff",
            Salt = salt,
            PasswordHash = hash,
            CreatedOn = DateTime.Now
        };

        users.Add(newUser);
        repository.Save(users);

        Logger.GetInstance().Log("Created account for " + username);

        return newUser;
    }

    /// <summary>
    /// Returns the user if the username and password are right, otherwise null.
    /// </summary>
    public User LogIn(string username, string password)
    {
        User user = FindUser(username);

        if (user == null)
            return null;

        if (!PasswordHasher.Verify(password, user.Salt, user.PasswordHash))
            return null;

        user.LastLogin = DateTime.Now;

        repository.Save(users);

        Logger.GetInstance().Log("User logged in: " + username);

        return user;
    }

    // ------------------------------------------------------------ Profile
    public void UpdateProfile(User user, string displayName, string email)
    {
        user.DisplayName = displayName;
        user.Email = email;
        repository.Save(users);
        Logger.GetInstance().Log("Updated profile.");
    }

    // ------------------------------------------------------------ Task 3
    /// <summary>
    /// Changes the password if currentPassword is right. Returns false if it is wrong.
    /// </summary>
    public bool ChangePassword(User user, string currentPassword, string newPassword)
    {
        if (!PasswordHasher.Verify(currentPassword, user.Salt, user.PasswordHash))
        return false;

        string newSalt = PasswordHasher.CreateSalt();
        string newHash = PasswordHasher.Hash(newPassword, newSalt);

        user.Salt = newSalt;
        user.PasswordHash = newHash;

        repository.Save(users);
        Logger.GetInstance().Log("Password changed for " + user.Username);

        return true;
    }
}

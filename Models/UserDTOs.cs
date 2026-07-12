namespace AuthenticationAPI.Models;

public record RegisterModel(string Username, string Email, string Password);
public record UpdateProfileModel(string FullName, string Bio);
public record UserProfileModel(string Id, string FullName, string Email, string Bio, DateTime CreatedAt);
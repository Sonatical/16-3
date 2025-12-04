namespace CustomerMaintenance;

public class Customer
{
    public Customer() { }

    public Customer(string firstName, string lastName, string email) =>
        (this.FirstName, this.LastName, this.Email) = (firstName, lastName, email);
    /// <summary>
    /// First name creator and setter
    /// </summary>
    public string FirstName { get; set; } = "";
    /// <summary>
    /// Last name creator and setter
    /// </summary>
    public string LastName { get; set; } = "";
    /// <summary>
    /// Email creator and setter
    /// </summary>
    public string Email { get; set; } = "";
    /// <summary>
    /// Displays all 3 above
    /// </summary>
    /// <returns></returns>
    public string GetDisplayText() => $"{FirstName} {LastName}, {Email}";
}

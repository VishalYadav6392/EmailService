using MailKit.Net.Smtp;
using MimeKit;
using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        string filePath = @"C:\EmailSender\emails.txt"; // email file

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Email file not found!");
            return;
        }

        string[] emails = File.ReadAllLines(filePath);

        foreach (string email in emails)
        {
            if (string.IsNullOrWhiteSpace(email))
                continue;

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Vishal", "vishal0505120@gmail.com"));
                message.To.Add(new MailboxAddress("", email.Trim()));
                message.Subject = "Test Email from Console App";

                message.Body = new TextPart("plain")
                {
                    Text = "Hello! I am Vishal.I have craeted a console app to send email .This is a testing mail from consoleApp. Please ignore this message. No action is required from your side.\r\n\r\nThank you for your understanding."
                };

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync("vishal0505120@gmail.com", "qfev fmps esob sfpo");
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }

                Console.WriteLine($" Email sent: {email}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send to {email}: {ex.Message}");
            }
        }

        Console.WriteLine("\nAll emails processed.");
    }
}

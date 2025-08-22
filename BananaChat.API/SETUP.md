# BananaChat API Setup Guide

## 🔐 Security Configuration

This application uses encrypted configuration to protect sensitive data. Follow these steps to set up your local development environment securely.

## 📋 Prerequisites

1. **Gmail Account** with 2-Factor Authentication enabled
2. **App Password** generated for Gmail
3. **.NET 8.0 SDK**

## 🚀 Setup Steps

### 1. Create Local Configuration

Copy the template file and create your local configuration:

```bash
cp appsettings.Template.json appsettings.Development.json
```

### 2. Generate Encryption Keys

Run the encryption tool to generate your keys:

```bash
cd Tools
dotnet run
```

Choose option 1 to generate encryption keys, then copy the Key and IV values.

### 3. Encrypt Your Gmail Password

1. In the encryption tool, choose option 2
2. Enter your Gmail app password (not your regular password!)
3. Copy the encrypted value

### 4. Update Configuration

Edit `appsettings.Development.json` and replace:

- `your_gmail_address@gmail.com` → Your actual Gmail address
- `your_encrypted_password_here` → Your encrypted Gmail app password
- `your_encryption_key_here` → Your generated encryption key
- `your_encryption_iv_here` → Your generated encryption IV
- `your_jwt_secret_here` → A strong random string for JWT signing

### 5. Gmail App Password Setup

1. Go to your Google Account settings
2. Navigate to Security → 2-Step Verification
3. Generate an App Password for "Mail"
4. Use this app password (not your regular Gmail password)

## 🔒 Security Notes

- ✅ `appsettings.Development.json` is ignored by Git
- ✅ Sensitive data is encrypted at rest
- ✅ Template file shows structure without secrets
- ❌ Never commit real credentials to the repository

## 🧪 Testing

After setup, test your configuration:

```bash
dotnet run
```

Then test the email endpoint:
```bash
POST http://localhost:5000/test-email
```

## 🚨 Troubleshooting

- **Email fails**: Check your Gmail app password and 2FA settings
- **Encryption errors**: Verify your Key and IV are correctly copied
- **Connection issues**: Ensure your Gmail account allows "less secure apps" or use app passwords

## 📚 Additional Resources

- [Gmail App Passwords Guide](https://support.google.com/accounts/answer/185833)
- [ASP.NET Core Configuration](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/configuration/)
- [User Secrets for Development](https://docs.microsoft.com/en-us/aspnet/core/security/app-secrets) 
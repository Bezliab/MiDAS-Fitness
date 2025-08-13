# Complete EmailJS Setup Guide for MiDAS Fitness

## 🚀 Quick Setup (5 minutes)

### Step 1: Create EmailJS Account
1. Go to **https://www.emailjs.com/**
2. Click "Sign Up" and create a free account
3. Verify your email address

### Step 2: Add Gmail Service
1. In EmailJS dashboard, click **"Email Services"**
2. Click **"Add New Service"**
3. Select **"Gmail"**
4. Click **"Connect Account"** and sign in with **Fadahunsimalik9@gmail.com**
5. Copy the **Service ID** (looks like: `service_abc123`)

### Step 3: Create Email Template
1. Click **"Email Templates"**
2. Click **"Create New Template"**
3. **Template Name:** `MiDAS Fitness Contact Form`
4. **Subject:** `{{subject}}`
5. **Content:** Copy and paste this HTML:

\`\`\`html
<div style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; background-color: #f9f9f9; padding: 20px;">
    <!-- Header -->
    <div style="background-color: #000; color: #fff; padding: 20px; text-align: center; border-radius: 8px 8px 0 0;">
        <h1 style="margin: 0; font-size: 24px;">🏋️ MiDAS FITNESS</h1>
        <p style="margin: 10px 0 0 0; font-size: 16px;">New Contact Form Submission</p>
    </div>
    
    <!-- Content -->
    <div style="background-color: #fff; padding: 30px; border-radius: 0 0 8px 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);">
        <h2 style="color: #333; margin-top: 0; border-bottom: 2px solid #ffc107; padding-bottom: 10px;">📋 Contact Details</h2>
        
        <table style="width: 100%; border-collapse: collapse; margin-bottom: 20px;">
            <tr style="background-color: #f8f9fa;">
                <td style="padding: 12px; border: 1px solid #dee2e6; font-weight: bold; color: #495057; width: 30%;">👤 Name:</td>
                <td style="padding: 12px; border: 1px solid #dee2e6; color: #333;">{{user_name}}</td>
            </tr>
            <tr>
                <td style="padding: 12px; border: 1px solid #dee2e6; font-weight: bold; color: #495057;">📧 Email:</td>
                <td style="padding: 12px; border: 1px solid #dee2e6; color: #333;">{{user_email}}</td>
            </tr>
            <tr style="background-color: #f8f9fa;">
                <td style="padding: 12px; border: 1px solid #dee2e6; font-weight: bold; color: #495057;">📱 Phone:</td>
                <td style="padding: 12px; border: 1px solid #dee2e6; color: #333;">{{user_phone}}</td>
            </tr>
            <tr>
                <td style="padding: 12px; border: 1px solid #dee2e6; font-weight: bold; color: #495057;">📍 Location:</td>
                <td style="padding: 12px; border: 1px solid #dee2e6; color: #333;">{{user_location}}</td>
            </tr>
            <tr style="background-color: #f8f9fa;">
                <td style="padding: 12px; border: 1px solid #dee2e6; font-weight: bold; color: #495057;">🏢 Preferred Gym:</td>
                <td style="padding: 12px; border: 1px solid #dee2e6; color: #333;">{{preferred_gym}}</td>
            </tr>
            <tr>
                <td style="padding: 12px; border: 1px solid #dee2e6; font-weight: bold; color: #495057;">🎯 Fitness Goal:</td>
                <td style="padding: 12px; border: 1px solid #dee2e6; color: #333;">{{fitness_goal}}</td>
            </tr>
        </table>
        
        <h3 style="color: #333; margin-bottom: 15px; border-bottom: 2px solid #ffc107; padding-bottom: 5px;">💬 Message:</h3>
        <div style="background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 20px; border-radius: 8px; margin-bottom: 20px;">
            <p style="margin: 0; color: #333; line-height: 1.6; font-size: 16px;">{{message}}</p>
        </div>
        
        <!-- Action Button -->
        <div style="text-align: center; margin: 30px 0;">
            <a href="mailto:{{user_email}}" style="background-color: #ffc107; color: #000; padding: 12px 30px; text-decoration: none; border-radius: 25px; font-weight: bold; display: inline-block;">
                📧 Reply to Customer
            </a>
        </div>
        
        <!-- Footer Info -->
        <div style="background-color: #e9ecef; padding: 15px; border-radius: 8px; margin-top: 20px;">
            <p style="margin: 0; font-size: 14px; color: #666;">
                <strong>📅 Submitted:</strong> {{submission_date}}<br>
                <strong>🔄 Reply to:</strong> {{user_email}}<br>
                <strong>🌐 Source:</strong> MiDAS Fitness Website Contact Form
            </p>
        </div>
    </div>
    
    <!-- Footer -->
    <div style="text-align: center; margin-top: 20px; color: #666; font-size: 12px;">
        <p>This email was automatically sent from the MiDAS Fitness website contact form.</p>
        <p style="margin-top: 10px;">
            <strong>MiDAS FITNESS</strong> | Building Stronger Bodies, Stronger Lives<br>
            📧 Fadahunsimalik9@gmail.com | 📱 +234 123 456 7890
        </p>
    </div>
</div>
\`\`\`

6. **Settings:**
   - **To Email:** `Fadahunsimalik9@gmail.com`
   - **Reply To:** `{{user_email}}`
   - **From Name:** `MiDAS Fitness Website`
7. Click **"Save"**
8. Copy the **Template ID** (looks like: `template_xyz789`)

### Step 4: Get Public Key
1. Click **"Account"** → **"General"**
2. Copy your **Public Key** (looks like: `user_def456`)

### Step 5: Update Your Website Code
In your `Contact.cshtml` file, find this section and replace the placeholder values:

\`\`\`javascript
const EMAILJS_CONFIG = {
    publicKey: 'user_def456',           // ← Your Public Key here
    serviceId: 'service_abc123',        // ← Your Service ID here  
    templateId: 'template_xyz789'       // ← Your Template ID here
};
\`\`\`

### Step 6: Test Everything! 🧪
1. Go to your contact form
2. Fill out all fields
3. Click "Send Message"
4. Check **Fadahunsimalik9@gmail.com** for the email
5. Reply to test the reply functionality

## ✅ What You Get:

### 📧 **Professional Emails:**
- Beautiful HTML formatted emails
- All customer information organized in a table
- Customer's message highlighted
- Direct reply button in email

### 🔄 **Two-Way Communication:**
- Company receives customer info at **Fadahunsimalik9@gmail.com**
- Company can reply directly to customer's email
- Customer receives replies in their inbox

### 🛡️ **Reliable & Secure:**
- No email credentials exposed
- 200 free emails per month
- Professional email delivery
- Error handling with fallback options

### 📱 **User-Friendly:**
- Works on all devices
- Real-time success/error messages
- Loading animations
- Form validation

## 🆘 Troubleshooting:

**❌ "Failed to send" error:**
- Check if all 3 IDs are correctly entered
- Verify Gmail account is connected
- Try refreshing the page

**❌ Email not received:**
- Check spam folder
- Verify template settings
- Test with a different email first

**❌ Can't reply to customer:**
- Ensure Reply-To is set to `{{user_email}}`
- Check if customer email is valid

## 🎯 Free Plan Limits:
- **200 emails/month** (perfect for most businesses)
- Upgrade to paid plan if you need more

---

**🚀 Ready to go live!** Your contact form will now send professional emails directly to your Gmail inbox, and you can reply to customers seamlessly!

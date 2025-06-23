# EmailJS Setup Instructions for MiDAS Fitness Contact Form

## Step 1: Create EmailJS Account
1. Go to [EmailJS.com](https://www.emailjs.com/)
2. Sign up for a free account
3. Verify your email address

## Step 2: Add Email Service
1. Go to "Email Services" in your EmailJS dashboard
2. Click "Add New Service"
3. Choose "Gmail" (since you're using Gmail)
4. Connect your Gmail account (Fadahunsimalik9@gmail.com)
5. Note down the **Service ID** (e.g., "service_xyz123")

## Step 3: Create Email Template
1. Go to "Email Templates" in your dashboard
2. Click "Create New Template"
3. Use the template provided in `emailjs-template.html`
4. Set the following template variables:
   - `{{user_name}}` - Customer's name
   - `{{user_email}}` - Customer's email (for reply-to)
   - `{{user_phone}}` - Customer's phone
   - `{{user_location}}` - Customer's location
   - `{{preferred_gym}}` - Preferred gym location
   - `{{fitness_goal}}` - Customer's fitness goal
   - `{{message}}` - Customer's message
5. Set "To Email" to: `Fadahunsimalik9@gmail.com`
6. Set "Reply To" to: `{{user_email}}`
7. Note down the **Template ID** (e.g., "template_abc456")

## Step 4: Get Public Key
1. Go to "Account" → "General"
2. Find your **Public Key** (e.g., "user_def789")

## Step 5: Update the Code
Replace these placeholders in the contact form:
- `YOUR_PUBLIC_KEY` → Your actual public key
- `YOUR_SERVICE_ID` → Your Gmail service ID
- `YOUR_TEMPLATE_ID` → Your template ID

## Step 6: Test the Form
1. Fill out the contact form on your website
2. Check if email arrives at Fadahunsimalik9@gmail.com
3. Reply to the email to test the reply-to functionality

## Features Included:
- ✅ Direct email sending to company email
- ✅ Professional email template with all form data
- ✅ Reply-to functionality (company can reply directly to customer)
- ✅ Error handling and success messages
- ✅ Loading states and form validation
- ✅ Mobile-responsive design

## Monthly Limits (Free Plan):
- 200 emails per month
- Upgrade to paid plan for higher limits if needed

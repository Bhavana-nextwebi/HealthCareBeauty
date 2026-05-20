<%@ Page Title="" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="app-link.aspx.cs" Inherits="app_link" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
.app-section {
  padding: clamp(50px, 8vw, 140px) 24px clamp(60px, 10vw, 110px);
  text-align: center;
  background: #fff;
  color: #000;
  max-width: 900px;
  margin: clamp(100px, 10vw, 100px) auto;

  border-radius: 22px;
  box-shadow: 0 10px 40px rgba(0, 0, 0, 0.06);
  transition: transform 0.4s ease, box-shadow 0.4s ease;
}

/* Section hover */
@media (hover: hover) {
  .app-section:hover {
    transform: translateY(-6px);
    box-shadow: 0 20px 60px rgba(0, 0, 0, 0.12);
  }
}

/* Heading */
.app-section h2 {
  font-size: clamp(26px, 4vw, 40px);
  font-weight: 700;
  letter-spacing: -0.5px;
  margin-bottom: 16px;
}

/* Description */
.app-section p {
  font-size: clamp(15px, 2.5vw, 18px);
  line-height: 1.7;
  max-width: 620px;
  margin: 0 auto 35px;
  color: #333;
}

/* Button */
.google-play-btn {
  display: inline-flex;
  align-items: center;
  gap: 10px;
      box-shadow: 0 0px 4px rgba(0, 0, 0, 0.25);

  padding: clamp(12px, 3vw, 14px) clamp(24px, 6vw, 36px);
  border: 2px solid #000;
  border-radius: 999px;
  color: #000;
  text-decoration: none;
  font-size: clamp(14px, 4vw, 16px);
  font-weight: 600;
  transition: all 0.3s ease;
}

/* Button icon */
.playstore-icon {
  width: 18px;
  height: auto;
  display: block;
}

/* Button hover */
@media (hover: hover) {
  .app-btn:hover {
    background: #000;
    color: #fff;
    transform: scale(1.05);
    box-shadow: 0 10px 25px rgba(0, 0, 0, 0.25);
  }
}

/* Focus for accessibility */
.app-btn:focus-visible {
  outline: none;
  box-shadow: 0 0 0 3px rgba(0,0,0,0.25);
}

/* Mobile tweak */
@media (max-width: 576px) {
  .app-section {
    border-radius: 14px;
  }
}

    </style>

     <title>Healthcare Beauty App – Shop Trusted Healthcare Products Online</title>

    <meta property="og:title" content="Healthcare Beauty App – Shop Trusted Healthcare Products Online" />
<meta property="og:description" content="Buy genuine healthcare and beauty products at the best prices. Easy ordering, secure checkout, and fast delivery. Download the Healthcare Beauty app today." />
<meta property="og:type" content="website" />
<meta property="og:url" content="https://www.healthcarebeauty.in/app-link.aspx" />
<meta property="og:image" content="https://www.healthcarebeauty.in/images/banner/new/banner2.jpg" />
<meta property="og:image:width" content="1200" />
<meta property="og:image:height" content="630" />
<meta property="og:image:type" content="image/jpeg" />
<meta name="twitter:card" content="summary_large_image" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
  <section class="app-section">
  <h2>HealthCareBeauty Mobile App</h2>
  <p>
    We developed a modern mobile application for Healthcare & Beauty services,
    designed for a smooth and user-friendly experience.
  </p>

<a href="https://play.google.com/store/apps/details?id=com.healthcarebeauty.app" target="_blank" class="google-play-btn border-white" contenteditable="false" style="cursor: pointer;">
                                                <img src="/img/playstore.png" width="40" alt="playstore.png">
                                                <span class="text-dark">Get it on Google Play</span>
                                            </a>
</section>

    <script>
setTimeout(function () {
  window.location.href="https://play.google.com/store/apps/details?id=com.healthcarebeauty.app";
}, 3000);
    </script>
</asp:Content>


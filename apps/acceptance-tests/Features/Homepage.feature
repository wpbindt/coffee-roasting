Feature: Home roasting reference
  As someone learning to roast coffee
  I want the homepage to point me at the Kaffelogic home roasting guide
  So that I can read up on the machine I am roasting with

  Scenario: The homepage links to the Kaffelogic home roasting page
    Given I am on the homepage
    Then there is exactly one link to "https://www.kaffelogic.com/pages/home-roasting"

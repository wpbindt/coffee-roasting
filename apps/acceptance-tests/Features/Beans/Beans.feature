Feature: Coffee beans
  As a roaster
  I want to add coffee beans to the application
  So I can keep track of which beans I use in my roasts

  Scenario: No saved beans
    Given I add a roaster named "Dak"
    Then "Dak" sees no beans

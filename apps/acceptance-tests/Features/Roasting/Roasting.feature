Feature: Roasting coffee
  As a roaster
  I want to save information about my roasts
  So I can track my recipes over time, and adjust my roasting accordingly

  @ui
  Scenario: Roasters can add roasts
    Given I add a roaster named "Bob"
    When "Bob" adds a bean:
        | Name       |
        | Milky cake |
    When "Bob" roasts "Milky cake" with the roaster settings set to 10:00 and heat 5
    Then I can see a roast of "Milky cake" with heat 5 and duration 10:00 in "Bob"'s roasts list

  Scenario: Roasts must have a positive heat
    Given I add a roaster named "Bob"
    When "Bob" adds a bean:
        | Name       |
        | Milky cake |
    Then "Bob" cannot roast "Milky cake" with the roaster settings set to 10:00 and heat -1

  Scenario: Roasts must use a bean the roaster has saved
    Given I add a roaster named "Bob"
    Then "Bob" cannot roast "Lemongrass" with the roaster settings set to 10:00 and heat 5

  Scenario: Roasts have a time associated with them
    Given I add a roaster named "Bob"
    Given The time is "2023-11-13T20:30:21Z" on "Bob"'s watch
    When "Bob" adds a bean:
        | Name       |
        | Milky cake |
    When "Bob" roasts "Milky cake" with the roaster settings set to 10:00 and heat 5
    Then "Bob" can see a roast was done at "2023-11-13T20:30:21Z"

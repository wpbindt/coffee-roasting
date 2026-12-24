Feature: Coffee beans
  As a roaster
  I want to add coffee beans to the application
  So I can keep track of which beans I use in my roasts

  Scenario: No saved beans
    Given I add a roaster named "Dak"
    Then "Dak" sees the following beans:
        | Name |

  Scenario: Save one type of bean
    Given I add a roaster named "Dak"
    When "Dak" adds a bean:
        | Name       |
        | Milky cake |
    Then "Dak" sees the following beans:
        | Name |
        | Milky cake |

  @ui
  Scenario: Save two types of beans
    Given I add a roaster named "Dak"
    When "Dak" adds a bean:
        | Name       |
        | Milky cake |
    When "Dak" adds a bean:
        | Name       |
        | Lemongrass |
    Then "Dak" sees the following beans:
        | Name |
        | Milky cake |
        | Lemongrass |

  @skip
  Scenario: Save a bean's variety, process and origin
    Given I add a roaster named "Dak"
    When "Dak" adds a bean:
        | Name       | Variety | Process | Origin   |
        | Milky cake | Bourbon | Washed  | Ethiopia |
    Then "Dak" sees the following beans:
        | Name       | Variety | Process | Origin   |
        | Milky cake | Bourbon | Washed  | Ethiopia |

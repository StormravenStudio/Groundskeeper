Feature: Groundskeeper - switching off what shouldn't be cleared
  Spec 001, User Story 5. Built in phase 8. Switches are pressed in the options window, as the
  player does. See us1-clearing.feature for the test map.

  Background:
    Given the master test save "gk-base" is up to date
    And the save "gk-base" is loaded
    And the loaded map matches the master test map definition
    And the mod's options are at their starting values
    And the pawn "Wren" stands at (96, 102)

  @us5 @window @master-save
  Scenario: US5-1, US5-4 - the six switches as they come, and Return to Default puts all back but the areas
    Given the ground from (100, 100) to (106, 104) is marked for ground clearing
    When I open the options of Groundskeeper
    Then the options show the switch "Plants" as on
    And the options show the switch "Trees" as on
    And the options show the switch "Rock chunks" as on
    And the options show the switch "Sand" as on
    And the options show the switch "Snow" as on
    And the options show the switch "Keep the area clean" as off
    When I switch "Plants" off in the options
    And I switch "Trees" off in the options
    And I switch "Rock chunks" off in the options
    And I switch "Sand" off in the options
    And I switch "Snow" off in the options
    And I switch "Keep the area clean" on in the options
    And I tick "Plant_Grass" in the options
    And I press Return to Default in the options
    Then the options show the switch "Plants" as on
    And the options show the switch "Trees" as on
    And the options show the switch "Rock chunks" as on
    And the options show the switch "Sand" as on
    And the options show the switch "Snow" as on
    And the options show the switch "Keep the area clean" as off
    And the ticked plants are exactly the starting plants in this game
    And the ground-clearing area is exactly the ground from (100, 100) to (106, 104)
    And no errors were logged

  # One cell holds snow and sand together: with Sand off only the snow may go.
  @us5 @requires:Odyssey @master-save @slow @timeout:900
  Scenario: US5-2, US5-3 - what is switched off stays, and a switch works straight away
    Given a "Plant_Grass" grows at (102, 100)
    And a "Plant_TreeOak" grows at (102, 102)
    And a "ChunkGranite" lies at (102, 104)
    And snow lies 1.0 deep from (104, 100) to (104, 100)
    And sand lies 1.0 deep from (104, 102) to (104, 102)
    And snow lies 1.0 deep from (104, 104) to (104, 104)
    And sand lies 1.0 deep from (104, 104) to (104, 104)
    And the ground from (100, 100) to (106, 104) is marked for ground clearing
    When I open the options of Groundskeeper
    And I switch "Trees" off in the options
    And I switch "Sand" off in the options
    And I close all dialogs
    Given "Wren" does only "PlantCutting, Hauling, Cleaning" work
    When the game runs until there is no "Plant_Grass" at (102, 100), for at most 5000 ticks
    And the game runs until there is no "ChunkGranite" at (102, 104), for at most 5000 ticks
    And the game runs until there is no snow from (104, 100) to (104, 104), for at most 10000 ticks
    And the game runs for 1500 ticks
    Then the "Plant_TreeOak" at (102, 102) is unharmed
    And sand still lies from (104, 102) to (104, 102)
    And sand still lies from (104, 104) to (104, 104)
    When I open the options of Groundskeeper
    And I switch "Trees" on in the options
    And I switch "Sand" on in the options
    And I switch "Rock chunks" off in the options
    And I close all dialogs
    Given a "ChunkGranite" lies at (103, 103)
    When the game runs until there is no "Plant_TreeOak" at (102, 102), for at most 5000 ticks
    And the game runs until there is no sand from (104, 102) to (104, 104), for at most 10000 ticks
    And the game runs for 1500 ticks
    Then there is a "ChunkGranite" at (103, 103)
    And no errors were logged

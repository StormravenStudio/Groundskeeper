Feature: Groundskeeper - keeping the area clean too
  Spec 001, User Story 6. Built in phase 8. The test map has no home area until a scenario marks
  one, and the home-area filth is the control: the same colonist cleans it the game's own way.
  See us1-clearing.feature for the test map.

  Background:
    Given the master test save "gk-base" is up to date
    And the save "gk-base" is loaded
    And the loaded map matches the master test map definition
    And the mod's options are at their starting values
    And the pawn "Wren" stands at (96, 102)
    And the ground from (100, 100) to (106, 104) is marked for ground clearing

  @us6 @master-save @slow @timeout:900
  Scenario: US6-1, US6-2, US6-3, US6-5, US6-6 - filth, blood and rubble are cleaned only while the switch is on
    Given the home area covers (120, 100) to (122, 104)
    And filth "Filth_Dirt" lies at (102, 102)
    And filth "Filth_Blood" lies at (103, 102)
    And filth "Filth_RubbleBuilding" lies at (104, 102)
    And filth "Filth_Dirt" lies at (109, 102)
    And filth "Filth_Dirt" lies at (121, 101)
    And "Wren" does only "Cleaning" work
    When the game runs until there is no "Filth_Dirt" at (121, 101), for at most 5000 ticks
    And the game runs for 1500 ticks
    Then there is a "Filth_Dirt" at (102, 102)
    And there is a "Filth_Blood" at (103, 102)
    And there is a "Filth_RubbleBuilding" at (104, 102)
    When I open the options of Groundskeeper
    And I switch "Keep the area clean" on in the options
    And I close all dialogs
    And the game runs until "Wren" is doing the job "GK_CleanInArea", for at most 1000 ticks
    Then the activity of "Wren" reads "cleaning "
    When the game runs until there is no "Filth_Dirt" at (102, 102), for at most 5000 ticks
    And the game runs until there is no "Filth_Blood" at (103, 102), for at most 5000 ticks
    And the game runs until there is no "Filth_RubbleBuilding" at (104, 102), for at most 5000 ticks
    And the game runs for 600 ticks
    Then there is a "Filth_Dirt" at (109, 102)
    Given filth "Filth_Blood" lies at (103, 103)
    When the game runs until there is no "Filth_Blood" at (103, 103), for at most 5000 ticks
    And I open the options of Groundskeeper
    And I switch "Keep the area clean" off in the options
    And I close all dialogs
    Given filth "Filth_Blood" lies at (103, 101)
    And filth "Filth_Dirt" lies at (121, 103)
    When the game runs until there is no "Filth_Dirt" at (121, 103), for at most 5000 ticks
    And the game runs for 1500 ticks
    Then there is a "Filth_Blood" at (103, 101)
    And no errors were logged

  @us6 @master-save @slow @timeout:900
  Scenario: US6-4, Edge - the home area is cleaned first, and shared ground is cleaned as home
    Given the home area covers (130, 100) to (132, 104)
    And the home area covers (106, 100) to (106, 104)
    And filth "Filth_Dirt" lies at (131, 102)
    And filth "Filth_Dirt" lies at (106, 102)
    And filth "Filth_Dirt" lies at (100, 102)
    When I open the options of Groundskeeper
    And I switch "Keep the area clean" on in the options
    And I close all dialogs
    And the game runs for 600 ticks
    Given "Wren" does only "Cleaning" work
    Then the work "GK_CleanFilthInArea" is not offered to "Wren" at (106, 102)
    And the work "CleanFilth" is offered to "Wren" at (106, 102)
    And the work "GK_CleanFilthInArea" is offered to "Wren" at (100, 102)
    When the game runs until there is no "Filth_Dirt" at (131, 102), for at most 5000 ticks
    # Nearer than both home patches, and still waiting.
    Then there is a "Filth_Dirt" at (100, 102)
    And there is no "Filth_Dirt" at (106, 102)
    When the game runs until there is no "Filth_Dirt" at (100, 102), for at most 5000 ticks
    Then no errors were logged

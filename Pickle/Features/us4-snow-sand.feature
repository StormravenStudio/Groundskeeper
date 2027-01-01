Feature: Groundskeeper - sand and snow are cleared away
  Spec 001, User Story 4. Built in phase 7; nothing here needs a later phase. The sand scenario
  needs Odyssey and is skipped without it. US4-4 (without the DLC) is this file and the others run
  again with a base-game-only mod list. See us1-clearing.feature for the test map.

  Background:
    Given the master test save "gk-base" is up to date
    And the save "gk-base" is loaded
    And the loaded map matches the master test map definition
    And the mod's options are at their starting values
    And the pawn "Wren" stands at (96, 102)

  @us4 @master-save @slow @timeout:900
  Scenario: US4-1, US4-3, US4-4, US4-5 - snow goes from the area, again after a new fall, and the game's own area still works
    Given snow lies 1.0 deep from (98, 98) to (106, 106)
    And snow lies 1.0 deep from (112, 100) to (113, 101)
    And the game's snow-clearing area covers (112, 100) to (113, 101)
    And the ground from (100, 100) to (104, 104) is marked for ground clearing
    And "Wren" does only "Cleaning" work
    When the game runs until "Wren" is doing the job "GK_ClearSnowInArea", for at most 5000 ticks
    Then the activity of "Wren" reads "clearing snow"
    When the game runs until there is no snow from (100, 100) to (104, 104), for at most 20000 ticks
    Then there is no snow from (112, 100) to (113, 101)
    And snow still lies from (98, 98) to (106, 99)
    And snow still lies from (105, 100) to (106, 106)
    Given snow lies 1.0 deep from (101, 101) to (102, 102)
    When the game runs until there is no snow from (101, 101) to (102, 102), for at most 5000 ticks
    Then no errors were logged

  @us4 @requires:Odyssey @master-save @slow @timeout:900
  Scenario: US4-2, US4-3 - sand goes from the area the same way, and again when it settles anew
    Given sand lies 1.0 deep from (99, 99) to (104, 104)
    And the ground from (100, 100) to (102, 102) is marked for ground clearing
    And "Wren" does only "Cleaning" work
    When the game runs until "Wren" is doing the job "GK_ClearSnowInArea", for at most 5000 ticks
    Then the activity of "Wren" reads "clearing sand"
    When the game runs until there is no sand from (100, 100) to (102, 102), for at most 10000 ticks
    Then sand still lies from (99, 99) to (104, 99)
    And sand still lies from (103, 100) to (104, 104)
    Given sand lies 1.0 deep from (101, 101) to (101, 101)
    When the game runs until there is no sand from (101, 101) to (101, 101), for at most 5000 ticks
    Then no errors were logged

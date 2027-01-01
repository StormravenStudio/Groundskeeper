Feature: Groundskeeper loads cleanly
  The first check after any change (spec FR-021, FR-022, SC-006): the mod loads on RimWorld 1.7
  after Harmony, its pictures and texts exist, and the game logged no errors, and no warnings
  involving Groundskeeper, on the way up. Passes from phase 2 on. Every phase runs this file.

  The scenarios tagged @wip check Defs that a later phase of tasks.md creates. Whoever builds that
  phase removes the @wip tag from the matching scenario, and changes nothing else in it.

  "With and without the DLCs": the normal run has every DLC. This file and the us files are run
  again with a base-game-only mod list (run-tests.ps1 -SaveDataFolder).

  @smoke @no-fixture
  Scenario: FR-021 - the mod loads after Harmony
    Then mod "stormravenstudio.groundskeeper" is loaded
    And mod "stormravenstudio.groundskeeper" loads after "brrainz.harmony"

  @smoke @no-fixture
  Scenario: US1-1 - both button pictures exist
    Then the texture "UI/Designators/GroundClearingOn" exists
    And the texture "UI/Designators/GroundClearingOff" exists

  @smoke @no-fixture
  Scenario: FR-022 - the texts of the buttons and the options have translation entries
    Then Groundskeeper has a translated text containing "Expand ground clearing"
    And Groundskeeper has a translated text containing "Clear ground clearing"
    And Groundskeeper has a translated text containing "Mark ground that colonists keep clear. They cut plants and trees, carry off rock chunks, and clear away sand and snow. Choose what to leave alone in the mod's options."
    And Groundskeeper has a translated text containing "Take ground out of the area that colonists keep clear. Nothing that was removed comes back."
    And Groundskeeper has a translated text containing "Colonists clear these from the marked area:"
    And Groundskeeper has a translated text containing "Rock chunks"
    And Groundskeeper has a translated text containing "Keep the area clean"
    And Groundskeeper has a translated text containing "Also clean up filth, blood and rubble there. Off from the start."
    And Groundskeeper has a translated text containing "Plants to leave alone"
    And Groundskeeper has a translated text containing "Ticked plants are never cut because of the area."
    And Groundskeeper has a translated text containing "All mods"
    And Groundskeeper has a translated text containing "Only show ticked"
    And Groundskeeper has a translated text containing "No plants found."
    And Groundskeeper has a translated text containing "Return to Default"

  @smoke @no-fixture
  Scenario: SC-006 - the game starts without errors, and without warnings involving Groundskeeper
    Then no errors were logged while the game started
    And no warnings involving Groundskeeper were logged while the game started

  # Remove @wip in phase 4.
  @smoke @no-fixture @us1
  Scenario: FR-009 - cutting in the area is plant cutting, after the colony's own
    Then def "GK_CutPlantsInArea" of type "WorkGiverDef" exists
    And def "GK_CutPlantsInArea" field "priorityInType" is "-10"
    And def "GK_CutInArea" of type "JobDef" exists

  # Remove @wip in phase 6.
  @smoke @no-fixture @us3
  Scenario: FR-009 - carrying chunks is hauling, after the colony's own
    Then def "GK_HaulChunksFromArea" of type "WorkGiverDef" exists
    And def "GK_HaulChunksFromArea" field "priorityInType" is "-10"

  # Remove @wip in phase 7.
  @smoke @no-fixture @us4
  Scenario: FR-009 - snow and sand are cleaning work, right after the game's own snow-clearing area
    Then def "GK_ClearSnowInArea" of type "WorkGiverDef" exists
    And def "GK_ClearSnowInArea" of type "WorkGiverDef" field "priorityInType" is "9"
    And def "GK_ClearSnowInArea" of type "JobDef" exists

  # Remove @wip in phase 8.
  @smoke @no-fixture @us6 @wip
  Scenario: FR-009 - cleaning the area is cleaning work, after the home area
    Then def "GK_CleanFilthInArea" of type "WorkGiverDef" exists
    And def "GK_CleanFilthInArea" field "priorityInType" is "-10"
    And def "GK_CleanInArea" of type "JobDef" exists

  # The master test save every other file relies on. Nothing of the mod's behaviour is used here.
  @harness @master-save @slow @timeout:600
  Scenario: Harness - the master save builds, loads, runs and is left alone
    Given the master test save "gk-base" is up to date
    And the save "gk-base" is loaded
    And the loaded map matches the master test map definition
    When the game runs for 600 ticks
    Then no errors were logged
    And the master test save "gk-base" was not changed

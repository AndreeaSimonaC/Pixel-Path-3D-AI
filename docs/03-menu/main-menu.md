---
type: menu
layer: reference
---
# Main menu and navigation
Scene `VRStudio_Walkin`. Known flow labels: Get Started, Select Module, Modeling, Animation, New Project, Load Project, My Projects. Original MenuNavigation fields: getStartedPanel, selectModulePanel, selectProjectPanel, animationSelectionPanel, projectNamePanel, userInputCanvasSizes, myProjectsPanel. Show appropriate state; hide unrelated panels. Back from browser returns to originating module using source context (original browserFromAnimation flag).

New modeling project: open name entry → validate/confirm → width/height/length number steppers → validate 1..64 → load Modeling_Main. Original NewProjectSetup used NumberStepper, MaxDimension=64, ProjectSettings.SetDimensions. Keep invalid inputs on screen with helpful feedback. Project dimensions are counts of cells, not physical meters. Animation selection leads to existing project or appropriate modeling path. Preserve exact labels where established; labels for confirmation/back and animation-specific selection not fully known.

Acceptance: every button triggers exactly one expected action; back navigation correct; no multiple overlapping panels; keyboard and steppers reachable; no invalid scene transition; UI visible from intended entry pose.


## V3 visible labels and transitions
Welcome panel: WELCOME!, “Design your models. Bring them to life.” and GET STARTED with play icon. Name panel: CHOOSE A NAME, outlined input, keyboard, back control near upper right. Browser: MY PROJECTS, outlined horizontal folder-icon rows and back control. Sample names such as TEST and Test Project are demo data, not built-in requirements. Right shelf in modeling: SAVE, ANIMATE, EXIT. Selecting transition to animation shows a confirmation panel reading SAVE AND GO TO ANIMATION? with Yes and Cancel. Animation shelf replaces ANIMATE with MODEL. Preserve save confirmation behavior; other exact dialog strings require verification.

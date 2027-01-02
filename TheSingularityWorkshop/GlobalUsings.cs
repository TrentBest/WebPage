#if WORKSHOP_USE_REPOSITORY_SOURCES || WORKSHOP_USE_GUI_SOURCE
global using TheSingularityWorkshop.Gui;
global using TheSingularityWorkshop.Workshop.Gui;
global using ElementBuilder = TheSingularityWorkshop.Gui.ElementBuilder;
#else
global using TheSingularityWorkshop.Workshop.Gui;
global using ElementBuilder = TheSingularityWorkshop.Workshop.Gui.ElementBuilder;
#endif

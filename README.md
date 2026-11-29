This program lets you set up the master and slave radios using the OmniRig application. 
You select your radio brand for Rig1 and Rig2 and set the serial information. 
In this state, it reads the master and slave frequencies for the first time, and by pressing the Sync button, 
it sets the slave frequency to match the master so you can monitor it. That's how this app is used.
The radios that can be set in OmniRig are automatically detected, and their model and frequency are displayed.

★2026/Nov/19 changed Timer set up time.
Changed from a fixed 1-second timer to allow setting any timer from 1 to 60 seconds using NumericUpDown.

★2026/Nov/22 OmniRig Library version display.
Display the OmniRig library version set to be used (like 1.0 or 2.1) after the identification information of 
OmniRig library versions 1.0 and 2.1 in read-only mode of the main form name for two units.

★2026/Nov/29 V1.9
・Form2 mode setting window addition
・Rig1 mode reading correspondence
・Rig1 mode setting correspondence
・It functions and adds it to all automatic synchronization
・Status indication improvement
・It is form name partial change to Auto Sync Tool

★2026/Nov/30 V1.10
- Made update interval settings support decimals (0.1 sec to 10.0 sec)
- Send frequency sync only when changes occur
- Send mode sync only when changes occur
- Added serial communication debug display
- Reduced CAT communication load
- Improved fully automatic sync processing

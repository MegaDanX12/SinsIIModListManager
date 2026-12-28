# Sins Of A Solar Empire II Mod List Manager

This application allows to manage the active mods for Sins of a Solar Empire II.

## Basic functions

This app allows to:

- Add or remove mods from the list
- Change the load order

All changes made (and saved) with this app will already be applied when the game is started.

Currently download and update of mods is not possible.

## Presets

This app, also, can create mod presets which allow changing the active mods in a faster way.

Presets are identified by name and support the following operations:

- Creation of new preset
- Removal of single already existing preset
- Preset loading in active mods
- External preset(s) import
- Preset(s) export
- Creation of new preset from active mods
- Presets merging

The mods inside a preset are managed in the same way as the active mods.

## Playlists

This app supports playlists made through the game modding menu.

Playlists can't be modified directly but they can be managed by associating them with a preset, this can be done by using the "Load playlist" option in the "Playlist" menu, which will create a new preset associated with the loaded playlist.

A preset can also be associated with a playlist by converting it, this can be done by using the "Convert preset to a playlist" option in the "Playlist" menu, which will create the playlist and associate it with the selected preset.

If the setting is enabled and there are playlists that are not associated with a preset, for each of those a new preset will be created and the playlist associated with it.

Presets can be associated with a new playlist on creation if the related setting is enabled.
Changes to a preset will reflect in the associated playlist if the related setting is enabled.

## Other functions

### Automatic saving

If enabled, changes to the active mod list or the active preset mod list will be automatically saved.

#### Save on event
Changes can be saved automatically on the following events:

- Mod order is changed
- Mod is added to the list
- Mod is removed from the list

Automatic saving can be enabled for one or more of this events.
The preset mods list and the active mods list have independent settings.

N.B.: if an event occurs all changes will be saved, not just the one that caused it.

#### Timed save
Changes can be saved after a certain amount of time has passed.
The user can enable automatic saving after 1, 2, 3, 5 or 10 minutes.

The preset mods list and the active mods list have independent settings.

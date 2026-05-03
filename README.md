# WinUI3SampleStarterApp

This repo is intended to serve as a quickstart for a WinUI 3 desktop app project, covering proper implentation and usage of:

- Custom TitleBar implementation, including an app icon, title, subtitle, search box, profile picture, and example usage of `TitleBarHeightOption` + `TitleBarTheme`
- Mica (Alt) SystemBackdrop
- App Navigation using `NavigationView`, `Frame`, and `Page` controls
- Settings page with functional theme selection (Light, Dark, and System (Default) modes), ensuring the `TitleBar` control appropriately adapts as necessary
- and more! 🥳

Much of this code has been made available by Microsoft through multiple different channels (i.e., Microsoft Docs, Blog posts, WinUI 3 Gallery, etc.) but rarely (if ever) are all the examples and sample code found together in a single place--that's what this project hopes to achieve.

---
### Future Plans

I intend to create another project (as time permits) to serve as a "Level 2" quickstart project, covering proper implentation and usage of `OAuth2Manager`, `Single-Instance App`, and how to redirect `AppActivation` requests to the main/single `AppInstance` when the activation request is coming from a `Protocol URI Launch`, enabling developers to do things like: 

1. Have users click a "login" button -> Launch a web browser for login ->
2. OAuth redirect to their app's protocol URI (for example, `my-app://auth/login`) ->
3. Then redirect that app launch request to the existing app instance, forwarding the params ->
4. Reading the params from the Protocol URI launch redirect (which was initially from the OAUth2 login redirect) ->
5. Validate user authentication.
 
I've already completed this privately on a few internal projects and I can confidently, and proudly, share that this process results in an ***incredibly seamless*** user experience!

---

# Screenshots

## Home Page

<img width="2332" height="1382" alt="SampleStarterAppLightMode" src="https://github.com/user-attachments/assets/322691b4-c732-4182-8594-cf00a8e2734c" />

## Settings Page

<img width="2332" height="1382" alt="SampleStarterAppDarkMode" src="https://github.com/user-attachments/assets/a46ddd69-e201-4cb0-8deb-aa86584961d0" />


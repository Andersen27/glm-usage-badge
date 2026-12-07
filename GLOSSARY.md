# GLM Usage Badge

A badge in the Windows taskbar that shows how much of a Z.ai GLM Coding Plan subscription is still available, so the allowance is visible without opening the Z.ai console.

## Language

**Badge**:
The piece of the app that lives in the Windows taskbar. It is either **Unauthorized** or in one of two modes, **Indicators mode** and **Icon mode**.

**Limit**:
One of the two spending caps of a Coding Plan subscription, each refilled on its own schedule: the **5-hour Limit** and the **Weekly Limit**.
_Avoid_: window, quota, credits

**Remaining**:
The share of a **Limit** that can still be spent, as a percentage of the **Limit**'s full size.
_Avoid_: usage, used, left

**Indicator**:
A ring with a percentage beside it, showing the **Remaining** share of one **Limit**.
_Avoid_: gauge, ring

**Badge icon**:
The icon the **Badge** shows in place of the **Indicators** in **Icon mode** and when **Unauthorized**.
_Avoid_: logo, ZCode icon

**Indicators mode**:
The **Badge** mode in which both **Indicators** are shown and the **Remaining** shares are kept current.

**Icon mode**:
The **Badge** mode in which only the **Badge icon** is shown and the **Remaining** shares are not refreshed.
_Avoid_: paused mode, off

**Authorization**:
The API key stored for the **Badge** that grants it access to the subscription's **Remaining** shares. The user enters it once.
_Avoid_: login, sign-in, token

**Unauthorized**:
The **Badge** state of having no valid **Authorization**. Only the **Badge icon** is shown, and clicking the **Badge** starts entering a new one instead of switching modes.
_Avoid_: logged out, unauthenticated

**Unauthorize**:
The user's act of deleting the stored **Authorization**, which puts the **Badge** into the **Unauthorized** state.
_Avoid_: sign out, log out, forget key

**Open with Windows**:
The setting that makes Windows start the **Badge** app at sign-in. It is off until the user turns it on, from the **Badge** menu or from Task Manager.
_Avoid_: autostart, autorun, startup

**Stale**:
The condition of the **Indicators** when the latest refresh has failed: they keep showing the last known **Remaining** shares, drained of color.
_Avoid_: error, offline

**No data**:
The condition of an **Indicator** whose **Remaining** share is unknown: the ring is empty and the percentage reads «—».
_Avoid_: empty, loading, unknown

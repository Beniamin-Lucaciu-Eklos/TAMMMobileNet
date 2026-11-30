# RetiAMM Quick Reference: Vertical Slices

## What is a Vertical Slice?
A vertical slice is a complete feature that cuts through **all layers** of the application:
- **UI** (What user sees)
- **ViewModel** (Handles UI logic & binding)
- **Business Logic** (Implements rules)
- **Data Access** (Persistence)
- **Communication** (External systems)

---

## The 3 Main Vertical Slices in RetiAMM

### Slice 1: LOGIN & AUTHENTICATION ✓ (Small & Self-Contained)
| Layer | Component | Responsibility |
|-------|-----------|-----------------|
| **UI** | `Security/LoginWindow.xaml` | Display login form |
| **ViewModel** | `Security/LoginViewModel.cs` | Handle credentials, validate input |
| **Business Logic** | `RETIAMM.BL/Security/AuthService.cs` | Verify credentials, create tokens |
| **Data** | `UserAccountDB.LoadBy()` | Load user from database |
| **Result** | `App.UserContext.SetUserInfo()` | Store logged-in user globally |

**Key Files:**
```
RETIAMM/Security/
├─ LoginWindow.xaml
├─ LoginWindow.xaml.cs
├─ LoginViewModel.cs
└─ LoginStatusUserControl.xaml

RETIAMM.BL/Security/
├─ AuthenticationService.cs
├─ SecurityHelper.cs
└─ UserAccountDB.cs
```

**Flow Diagram:**
```
User Enters Credentials
         ↓
LoginViewModel validates input
         ↓
AuthenticationService verifies password
         ↓
UserAccountDB.LoadBy(username)
         ↓
Create UserToken
         ↓
App.UserContext.SetUserInfo()
         ↓
MainWindow displays
```

---

### Slice 2: DEVICE MANAGEMENT (Medium - Multi-Protocol)
| Layer | Component | Responsibility |
|-------|-----------|-----------------|
| **UI** | `Device/Views/DeviceConnectorView.xaml` | Show device connection UI |
| **ViewModel** | `Device/ViewModels/DeviceConnectorViewModel.cs` | Manage connection state |
| **Business Logic** | `RETIAMM.BL/Devices/DeviceService.cs` | Orchestrate device operations |
| **Communication** | `RETIAMM.Comm.DLMS/*` | Protocol-specific commands |
| **Data** | `DeviceDB.SaveConnectionInfo()` | Cache device connections |

**Key Files:**
```
RETIAMM/Device/
├─ Views/
│  ├─ DeviceConnectorView.xaml
│  ├─ Views/Meter/MeterView.xaml
│  └─ Views/Datalogger/DataloggerView.xaml
├─ ViewModels/
│  ├─ DeviceConnectorViewModel.cs
│  ├─ DeviceActivityBaseViewModel.cs
│  └─ ViewModels/Meter/MeterViewModel.cs
└─ Communication/
   └─ IDeviceAttachService.cs

RETIAMM.BL/Devices/
├─ Services/DeviceService.cs
├─ Services/DeviceFactory.cs
└─ Models/DeviceInfo.cs

RETIAMM.Comm.DLMS/
├─ DLMSConnection.cs
├─ DLMSClient.cs
└─ DLMSProtocol.cs

Available Protocols:
├─ RETIAMM.Comm.DLMS     ← Most common
├─ RETIAMM.Comm.Enigma
├─ RETIAMM.Comm.IEC21
├─ RETIAMM.Comm.Modbus
└─ RETIAMM.Comm.CTR
```

**Supported Device Types:**
- Meter (Smart meter)
- Datalogger (Data collection device)
- Gateway (Network gateway)
- Enigma (Specific device type)

**Flow Diagram:**
```
User Selects Device Type & Protocol
         ↓
DeviceConnectorViewModel.ConnectCommand
         ↓
DeviceFactory.Create(DeviceInfo)
         ↓
DeviceService.Connect()
         ↓
DLMS/Enigma/IEC21/Modbus/CTR Connection
         ↓
DeviceDB.SaveConnectionInfo()
         ↓
DeviceConnected = true
         ↓
Device Management UI Displays
```

---

### Slice 3: WORK ORDER EXECUTION (Complex - Multi-Step Operations)
| Layer | Component | Responsibility |
|-------|-----------|-----------------|
| **UI** | `WorkOrder/WorkOrderPerformWindow.xaml` | Show work order steps |
| **ViewModel** | `WorkOrder/WorkOrderPerformViewModel.cs` | Track execution progress |
| **Business Logic** | `RETIAMM.BL/WorkOrder/WorkOrderService.cs` | Execute steps sequentially |
| **Communication** | Device sends commands via protocol | Execute operations on device |
| **Data** | `WorkOrderDB.SaveResult()` | Store completion results |

**Key Files:**
```
RETIAMM/WorkOrder/
├─ WorkOrderPerformWindow.xaml
├─ WorkOrderPerformViewModel.cs
├─ WorkOrderDetailsViewModel.cs
└─ WorkOrderContents.cs

RETIAMM.BL/WorkOrder/
├─ WorkOrderService.cs
├─ WorkOrderExecutor.cs
├─ WorkOrderStep.cs
└─ WorkOrderDB.cs

Data Templates/
├─ WorkOrderForImport1.0.xml
└─ WorkOrderOutcome1.0.xml
```

**Work Order Structure:**
```
WorkOrder
├─ Header (ID, Device, Date, Status)
├─ Steps (List of operations)
│  ├─ Step 1: Read Register Value
│  ├─ Step 2: Update Configuration
│  └─ Step 3: Verify Changes
└─ Outcome (Success/Failure, Results)
```

**Flow Diagram:**
```
User Opens Work Order
         ↓
WorkOrderPerformWindow displays steps
         ↓
User clicks "Execute"
         ↓
WorkOrderService.ExecuteAsync()
         ↓
For each WorkOrderStep:
  ├─ Validate step preconditions
  ├─ Send command to device
  ├─ Wait for response
  ├─ Update ViewModel progress
  └─ Continue or stop on error
         ↓
WorkOrderDB.SaveResult()
         ↓
Display completion status
```

---

## Architecture Patterns

### MVVM (Model-View-ViewModel)
```
View (XAML)
    ↕ (Data Binding via {Binding})
ViewModel (Properties & Commands)
    ↕ (Method calls)
Model/Business Logic (Services & DB)
```

### Key Components

**RETIAMMValueInfo<T>** - Observable Property Wrapper
```csharp
// Instead of: public string Username { get; set; }
// Use:
public RETIAMMValueInfo<string> Username { get; set; }

// Benefits:
// ✓ Validation on change
// ✓ Change tracking
// ✓ Weak event handling (prevents memory leaks)
// ✓ Value comparison logic
```

**RelayCommand** - Command Implementation
```csharp
LoginCommand = new RelayCommand(
    execute: ExecuteLogin,        // Method to run
    canExecute: () => CanLogin()  // Enable/disable button
);
```

**Static Repository Pattern**
```csharp
UserAccountDB.LoadAll()           // Get all users
UserAccountDB.LoadBy(id)          // Get specific user
UserAccountDB.Save(entity)        // Create/Update
UserAccountDB.Delete(id)          // Delete
```

---

## Data Flow Patterns

### Pattern 1: Simple Value Change
```
User types in TextBox
         ↓
TextBox.Text → Binding → ViewModel.Username.Value
         ↓
RETIAMMValueInfo<string>.Value setter triggers
         ↓
PropertyChanged event fires
         ↓
Validation runs
         ↓
UI reflects valid/invalid state
```

### Pattern 2: Async Operation
```
User clicks Button
         ↓
Command executes ExecuteXxx()
         ↓
IsLoadingIndicator = true (Spinner shows)
         ↓
BackgroundTask: Call Service.DoSomethingAsync()
         ↓
Service returns result
         ↓
Update ViewModel properties
         ↓
IsLoadingIndicator = false (Spinner hides)
         ↓
UI updates with results
```

### Pattern 3: Device Communication
```
ViewModel calls Service.ReadValue()
         ↓
Service.GetConnection() → IDeviceConnection
         ↓
Connection.SendCommand(DLMS/Enigma/etc payload)
         ↓
Device responds
         ↓
Parse response → Extract value
         ↓
Update ViewModel
         ↓
Persist to DeviceDB
         ↓
UI bound properties update
```

---

## Adding a New Feature (Feature Template)

### Step 1: Create ViewModel
```csharp
// File: RETIAMM/MyFeature/MyViewModel.cs
public class MyViewModel : RETIAMMViewModelBase
{
    public RETIAMMValueInfo<string> InputValue { get; set; }
    public RelayCommand ExecuteCommand { get; set; }
    
    protected override void Initialize()
    {
        InputValue = new RETIAMMValueInfo<string>(this, "InputValue");
        ExecuteCommand = new RelayCommand(ExecuteOperation);
    }
    
    private void ExecuteOperation()
    {
        // Call business logic
        var result = MyService.DoSomething(InputValue.Value);
        // Update UI
    }
}
```

### Step 2: Create View (XAML)
```xaml
<!-- File: RETIAMM/MyFeature/MyWindow.xaml -->
<controls:MetroWindow x:Class="RETIAMM.MyFeature.MyWindow"
    Title="My Feature"
    Width="800" Height="600">
    
    <TextBox Text="{Binding InputValue.Value, UpdateSourceTrigger=PropertyChanged}" />
    <Button Command="{Binding ExecuteCommand}" Content="Execute" />
    
</controls:MetroWindow>
```

### Step 3: Create Business Logic Service
```csharp
// File: RETIAMM.BL/MyFeature/MyService.cs
public class MyService
{
    public static string DoSomething(string input)
    {
        // Implement business rules
        // Return result
    }
}
```

### Step 4: Add Navigation in App.xaml.cs
```csharp
// Add to App.OnStartup()
viewModel = new MyViewModel();
window = new MyWindow { DataContext = viewModel };
window.Show();
```

---

## File Naming Conventions

| Type | Convention | Example |
|------|-----------|---------|
| **ViewModel** | `{Feature}ViewModel.cs` | `LoginViewModel.cs` |
| **Window (XAML)** | `{Feature}Window.xaml` | `LoginWindow.xaml` |
| **UserControl** | `{Feature}UserControl.xaml` | `DeviceConnectorUserControl.xaml` |
| **Service** | `{Feature}Service.cs` | `DeviceService.cs` |
| **Database Access** | `{Entity}DB.cs` | `UserAccountDB.cs` |
| **Model/Entity** | `{EntityName}.cs` | `UserAccount.cs` |
| **Enum** | `{Name}Enum.cs` or just `{Name}` | `DeviceTypeEnum.cs` |

---

## Debugging Guide

### Finding Where a Feature Starts
```
1. Look for a Button/Menu item in XAML
2. Find the Command: {Binding SomeCommand}
3. Go to ViewModel: public RelayCommand SomeCommand
4. Find ExecuteSomeCommand() method
5. Follow method calls to Business Logic
```

### Finding Where Data is Saved
```
1. Search for "DB.Save" in codebase
2. Find the specific {Entity}DB.Save() call
3. Check RETIAMM.BL/DBSchema/ for Entity Framework context
4. Database is SQLite (see LocalStore folder)
```

### Finding Protocol Communication
```
1. Search for "IDeviceConnection"
2. Find the specific protocol implementation (DLMS, Enigma, etc)
3. Protocol files in RETIAMM.Comm.{ProtocolName}
4. Check protocol-specific command construction
```

---

## Key Dependencies & References

```
RETIAMM (UI)
  └─ References: RETIAMM.MVVM, RETIAMM.BL, RETIAMM.Common
  
RETIAMM.BL (Business Logic)
  └─ References: RETIAMM.Common, RETIAMM.Contracts, Entity Framework
  
RETIAMM.Comm.* (Communication)
  └─ References: RETIAMM.Common, Protocol-specific libraries
  
RETIAMM.Common (Shared)
  └─ References: Third-party utilities only
  
RETIAMM.Contracts (Interfaces)
  └─ References: None (contracts only)
```

---

## Example: Complete Feature Flow

### Scenario: User reads a meter register

```
1. UI Layer
   └─ MeterView.xaml: <Button Command="{Binding ReadRegisterCommand}" />

2. ViewModel Layer  
   └─ MeterViewModel.cs:
      public RelayCommand ReadRegisterCommand { get; set; }
      
      private async void ExecuteReadRegister()
      {
          IsLoading.SetValue(true);
          try
          {
              decimal value = await _service.ReadRegisterAsync(registerId);
              RegisterValue.SetValue(value);
              RegisterDB.SaveReading(new Reading { Value = value });
          }
          finally { IsLoading.SetValue(false); }
      }

3. Business Logic
   └─ MeterService.cs:
      public async Task<decimal> ReadRegisterAsync(int registerId)
      {
          var device = _connection.GetDevice();
          var response = await device.ReadRegister(registerId);
          return response.Value;
      }

4. Communication
   └─ DLMSConnection.cs:
      public async Task<RegisterResponse> ReadRegister(int registerId)
      {
          byte[] dlmsCommand = _protocol.CreateReadCommand(registerId);
          byte[] response = await _client.SendAsync(dlmsCommand);
          return _protocol.ParseReadResponse(response);
      }

5. Data Persistence
   └─ RegisterDB.cs:
      public static void SaveReading(Reading reading)
      {
          using (var context = new RETIAMM_DBEntities())
          {
              context.Readings.Add(reading);
              context.SaveChanges();
          }
      }

6. UI Update
   └─ XAML binding:
      <TextBlock Text="{Binding RegisterValue.Value}" />
      └─ Automatically displays: "123.45"
```

---

## Quick Lookup

**I want to...** | **Look here**
---|---
Add a new button to Login | `RETIAMM/Security/LoginWindow.xaml`
Change login validation | `RETIAMM/Security/LoginViewModel.cs` → SetupValidations()
Add a new communication protocol | Create new folder in `RETIAMM.Comm/`
Create a new device type | Create new folder in `RETIAMM/Device/Views/` + `ViewModels/`
Add a new database entity | `RETIAMM.BL/DBSchema/RETIAMM_DBContext.cs`
Change work order flow | `RETIAMM.BL/WorkOrder/WorkOrderService.cs`
Add a new permission | `RETIAMM.BL/Security/PermissionEnum.cs`
Debug device communication | Check `RETIAMM.Comm.DLMS/` logs
Save user settings | `RETIAMM.BL/LocalStore/UserSettingsDB.cs`
Display an error message | `MessageBoxEx.ShowError(ex)`

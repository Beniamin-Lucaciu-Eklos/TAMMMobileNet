# RetiAMM - Vertical Slice Architecture Analysis

## Overview
RetiAMM is a Windows-based utility management system built with **WPF (MVVM Pattern)** that manages smart meter devices, work orders, and configurations. This document provides a vertical slice analysis showing how features cut through all architectural layers.

---

## Application Architecture Layers

```
┌─────────────────────────────────────────┐
│  PRESENTATION LAYER (RETIAMM Folder)   │
│  ├─ XAML Views (UI Layout)              │
│  ├─ ViewModels (UI Logic & Binding)     │
│  └─ Value Binding Extensions            │
├─────────────────────────────────────────┤
│  BUSINESS LOGIC LAYER (RETIAMM.BL)     │
│  ├─ Domain Models                       │
│  ├─ Security Services                   │
│  ├─ Device Services                     │
│  └─ WorkOrder Services                  │
├─────────────────────────────────────────┤
│  DATA ACCESS LAYER (Local DB/Files)    │
│  ├─ SQLite Database (DBSchema)          │
│  ├─ XML Import/Export                   │
│  └─ LocalStore Services                 │
├─────────────────────────────────────────┤
│  COMMON LAYER (RETIAMM.Common)         │
│  ├─ Extensions & Helpers                │
│  ├─ Observable Collections              │
│  └─ Events & Messaging                  │
├─────────────────────────────────────────┤
│  COMMUNICATION LAYER (RETIAMM.Comm*)   │
│  ├─ DLMS Protocol                       │
│  ├─ Enigma Protocol                     │
│  ├─ IEC21 Protocol                      │
│  ├─ Modbus Protocol                     │
│  └─ CTR Protocol                        │
└─────────────────────────────────────────┘
```

---

## Vertical Slice #1: LOGIN FEATURE

### Feature Flow Diagram
```
USER ACTION: Enter credentials → Click Login Button
                    ↓
        LoginWindow (XAML) 
                    ↓
        LoginViewModel (Presentation Logic)
                    ↓
        Validation & Business Rules
                    ↓
        UserAccountDB.LoadBy() → Security.BL
                    ↓
        Authentication & Token Generation
                    ↓
        App.UserContext.Set() → Global State
                    ↓
        MainWindow Displayed
```

### Layer Breakdown

#### 1. **PRESENTATION LAYER**
**File**: [Security/LoginWindow.xaml](RETIAMM/Security/LoginWindow.xaml)
```xaml
<controls:MetroWindow x:Class="RETIAMM.Security.LoginWindow"
    Title="{StaticResource Login}"
    Width="600" Height="700">
    
    <KeyBinding Key="Enter" Command="{Binding LoginCommand}" />
    
    <!-- UI Controls bound to LoginViewModel properties -->
    <TextBox Binding="{Binding Username.Value, ...}" />
    <PasswordBox Binding="{Binding Password.Value, ...}" />
    <ComboBox ItemsSource="{Binding AZIItems}" 
              SelectedItem="{Binding SelectedAZI.Value}" />
</controls:MetroWindow>
```

**ViewModel**: [Security/LoginViewModel.cs](RETIAMM/Security/LoginViewModel.cs)
```csharp
public class LoginViewModel : RETIAMMViewModelBase
{
    public RETIAMMValueInfo<string> Username { get; set; }
    public RETIAMMValueInfo<string> Password { get; set; }
    public RETIAMMValueInfo<AZI> SelectedAZI { get; set; }
    public RelayCommand LoginCommand { get; set; }
    
    protected override void Initialize()
    {
        // Setup observable properties with change tracking
        Username = new RETIAMMValueInfo<string>(this, "Username");
        Password = new RETIAMMValueInfo<string>(this, "Password");
        
        // Load last used AZI (tenant/organization)
        List<AZI> aziEntries = AZIDB.LoadAll();
        AZIItems = new ObservableCollectionEx<AZI>(aziEntries);
    }
    
    private void SetupValidations()
    {
        // Fluent validation API
        this.AddValidationForFatal(() => SelectedAZI)
            .When(() => SelectedAZI.Value == null)
            .UseBrokenDescription(() => ResourcesHelper.FindResourceString("SelectCompany"));
            
        this.AddValidationForFatal(() => Username)
            .When(() => Username.Value.IsNullOrWhiteSpace());
    }
    
    private void ExecuteLogin()
    {
        // Load user account and verify credentials
        UserAccount userAccount = UserAccountDB.LoadBy(Username.Value);
        
        if (VerifyPassword(userAccount, Password.Value))
        {
            // Set global user context
            App.UserContext.SetUserInfo(userAccount, SelectedAZI.Value);
            
            // Navigate to main window
            Application.Current.MainWindow = new MainWindow();
        }
    }
}
```

#### 2. **BUSINESS LOGIC LAYER**
**File**: [RETIAMM.BL/Security/...](RETIAMM.BL/Security/)
```csharp
// Authentication Service
public class AuthenticationService
{
    public bool VerifyCredentials(string username, string password, int companyId)
    {
        // Load user account from DB
        var userAccount = UserAccountDB.LoadBy(username);
        
        // Decrypt and compare passwords
        string decryptedPassword = SecurityHelper.DecryptPassword(userAccount.EncryptedPassword);
        return decryptedPassword == password;
    }
    
    public UserToken GenerateToken(UserAccount userAccount)
    {
        // Create token with user permissions
        return new UserToken 
        { 
            UserId = userAccount.KOP,
            Username = userAccount.USN,
            Permissions = userAccount.GetPermissions(),
            ExpiresAt = DateTime.UtcNow.AddHours(8)
        };
    }
}
```

#### 3. **DATA ACCESS LAYER**
**Pattern**: Repository/Database abstraction
```csharp
// UserAccountDB - Static repository pattern
public static class UserAccountDB
{
    public static UserAccount LoadBy(string username)
    {
        using (var context = new RETIAMM_DBEntities())
        {
            return context.UserAccounts
                .FirstOrDefault(x => x.USN == username);
        }
    }
    
    public static void Save(UserAccount userAccount)
    {
        using (var context = new RETIAMM_DBEntities())
        {
            context.UserAccounts.AddOrUpdate(userAccount);
            context.SaveChanges();
        }
    }
}

// AZIDB - Organization/Tenant repository
public static class AZIDB
{
    public static List<AZI> LoadAll()
    {
        using (var context = new RETIAMM_DBEntities())
        {
            return context.AZIs.ToList();
        }
    }
}
```

#### 4. **DOMAIN MODELS**
```csharp
// Entity Framework Models
public class UserAccount
{
    public int KOP { get; set; }           // Operator ID
    public string USN { get; set; }        // Username
    public byte[] EncryptedPassword { get; set; }
    public int IDN { get; set; }           // Company ID (FK)
    public AZI AZI { get; set; }           // Navigation property
    public List<Permission> Permissions { get; set; }
}

public class AZI
{
    public int IDN { get; set; }           // Organization ID
    public string IDNAZ { get; set; }      // Organization name
    public List<UserAccount> Users { get; set; }
}
```

#### 5. **KEY BINDING MECHANISM**
**RETIAMMValueInfo<T>** - Custom observable property wrapper
```csharp
public class RETIAMMValueInfo<T> : INotifyPropertyChanged
{
    private T _value;
    
    public T Value 
    { 
        get { return _value; }
        set 
        { 
            if (!Equals(_value, value))
            {
                _value = value;
                OnPropertyChanged();
                RaiseValidation();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }
    
    // Validation support
    public List<string> Errors { get; set; }
    
    // Enables: binding="{Binding Username.Value}"
    // Auto-validation on value change
    // Change tracking for undo/redo
}
```

---

## Vertical Slice #2: DEVICE MANAGEMENT FEATURE

### Feature Architecture
```
User Interface Layer:
├─ Device/Views/
│  ├─ DeviceConnectorView.xaml       (Connection screen)
│  ├─ DeviceActivityUserControl.xaml (Read/Write operations)
│  └─ Views/Meter/MeterView.xaml    (Device-specific UI)
│
ViewModel Layer:
├─ Device/ViewModels/
│  ├─ DeviceConnectorViewModel       (Handles device discovery)
│  ├─ DeviceActivityBaseViewModel    (Read/Write logic)
│  └─ ViewModels/Meter/              (Device type viewmodels)
│
Business Logic Layer:
├─ RETIAMM.BL/Devices/
│  ├─ DeviceService                  (Orchestrates operations)
│  ├─ DeviceFactory                  (Creates device instances)
│  └─ Models/                        (Device models)
│
Communication Layer:
├─ RETIAMM.Comm/
│  ├─ RETIAMM.Comm.DLMS/            (DLMS Protocol)
│  ├─ RETIAMM.Comm.Enigma/          (Enigma Protocol)
│  └─ IDeviceConnection             (Common interface)
│
Data Layer:
└─ LocalStore/DeviceDB              (Device cache & history)
```

### Simplified Code Flow Example

**User Action**: User connects to a meter device

```csharp
// 1. VIEW (XAML) - User clicks "Connect" button
<Button Command="{Binding ConnectDeviceCommand}" 
        Content="Connect to Device" />

// 2. VIEWMODEL - Handle connection request
public class DeviceConnectorViewModel : RETIAMMViewModelBase
{
    public RelayCommand ConnectDeviceCommand { get; set; }
    
    private void ExecuteConnectDevice()
    {
        var deviceInfo = new DeviceInfo 
        { 
            Address = SelectedAddress.Value,
            Protocol = SelectedProtocol.Value,
            Port = SelectedPort.Value
        };
        
        // 3. BUSINESS LOGIC - Create device connection
        var device = DeviceFactory.Create(deviceInfo);
        var service = new DeviceService(device);
        
        // 4. COMMUNICATION LAYER - Execute protocol handshake
        bool connected = service.Connect();
        
        if (connected)
        {
            // 5. DATA LAYER - Cache connection info
            DeviceDB.SaveConnectionInfo(deviceInfo);
            DeviceConnected.SetValue(true);
        }
    }
}

// 3. BUSINESS LOGIC SERVICE
public class DeviceService
{
    private readonly IDeviceConnection _connection;
    
    public bool Connect()
    {
        _connection.Open();
        _connection.Authenticate(credentials);
        return _connection.IsConnected;
    }
    
    public async Task<IList<Register>> ReadRegistersAsync(int[] registerIds)
    {
        var readResult = await _connection.SendCommandAsync(
            new ReadCommand(registerIds)
        );
        return readResult.Registers;
    }
}

// 4. COMMUNICATION LAYER - Protocol specific
public class DLMSConnection : IDeviceConnection
{
    public void Open()
    {
        _client.Connect(Address, Port);
    }
    
    public async Task<ReadResponse> SendCommandAsync(ReadCommand cmd)
    {
        var dlmsCommand = _translator.ToDLMS(cmd);
        byte[] response = await _client.SendAsync(dlmsCommand);
        return _translator.FromDLMS(response);
    }
}

// 5. DATA LAYER - Persistence
public static class DeviceDB
{
    public static void SaveConnectionInfo(DeviceInfo info)
    {
        using (var context = new RETIAMM_DBEntities())
        {
            context.DeviceConnections.Add(new DeviceConnection
            {
                Address = info.Address,
                Protocol = info.Protocol.ToString(),
                LastConnected = DateTime.Now
            });
            context.SaveChanges();
        }
    }
}
```

---

## Vertical Slice #3: WORK ORDER EXECUTION

### Feature Scope
```
Feature: Execute a work order on a device

Layers Involved:
1. UI: WorkOrderPerformWindow → User interface
2. ViewModel: WorkOrderPerformViewModel → Work order logic
3. BL: WorkOrderService → Business rules & orchestration
4. Comm: Device communication → Execute work order steps
5. Data: WorkOrderDB → Persist results
```

### File Structure
```
RETIAMM/WorkOrder/
├─ WorkOrderPerformWindow.xaml         (UI)
├─ WorkOrderPerformWindow.xaml.cs      (UI Code-behind)
├─ WorkOrderPerformViewModel.cs        (ViewModel)
└─ WorkOrderContents.cs                (Value object)

RETIAMM.BL/WorkOrder/
├─ WorkOrderService.cs                 (BL)
├─ WorkOrderExecutor.cs                (Execution engine)
└─ WorkOrderStep.cs                    (Step model)

RETIAMM.Contracts/
└─ WorkOrder/IWorkOrderExecutor.cs     (Contract)
```

### Execution Flow
```
User Opens Work Order
    ↓
WorkOrderPerformWindow
    ├─ Binds to WorkOrderPerformViewModel
    ├─ Displays work order details
    └─ Shows execution progress
    ↓
User Clicks "Execute"
    ↓
WorkOrderPerformViewModel.ExecuteWorkOrderCommand
    ├─ Validates work order state
    ├─ Calls WorkOrderService.ExecuteAsync()
    ↓
WorkOrderService (Business Logic)
    ├─ Gets device connection
    ├─ Iterates work order steps
    ├─ For each step:
    │  ├─ Calls WorkOrderStep.Execute(device)
    │  ├─ Handles errors & retries
    │  └─ Updates progress in ViewModel
    ↓
Each WorkOrderStep
    ├─ Sends command to device via IDeviceConnection
    ├─ Waits for response
    └─ Returns result to service
    ↓
WorkOrderService
    ├─ Aggregates all step results
    ├─ Calls WorkOrderDB.SaveResult()
    └─ Returns completion status
    ↓
ViewModel Updates UI
    ├─ Shows success/failure
    ├─ Displays result details
    └─ Enables "Done" button
```

---

## Key Architectural Patterns Used

### 1. **MVVM Pattern**
```csharp
Model ←→ ViewModel ←→ View (XAML)
  ↑
  └─ INotifyPropertyChanged for data binding
```

### 2. **Observable Value Wrapper**
```csharp
// Instead of simple properties:
public string Username { get; set; }

// Use wrapped observable:
public RETIAMMValueInfo<string> Username { get; set; }
// Enables: change tracking, validation, weak event handling
```

### 3. **Repository/Static DB Access**
```csharp
// Pattern used throughout:
UserAccountDB.LoadAll()
UserAccountDB.LoadBy(id)
UserAccountDB.Save(entity)
UserAccountDB.Delete(id)
```

### 4. **Command Pattern**
```csharp
LoginCommand = new RelayCommand(ExecuteLogin, CanLogin);
// In XAML: Command="{Binding LoginCommand}"
```

### 5. **Factory Pattern**
```csharp
// Device creation abstracted
var device = DeviceFactory.Create(deviceInfo);
// Factory handles protocol-specific instantiation
```

### 6. **Dependency Injection (Partial)**
```csharp
// Services injected via constructor
public DeviceService(IDeviceConnection connection)
{
    _connection = connection;
}
```

### 7. **Pub/Sub Messaging**
```csharp
// App-wide message broadcasting
App.Current.SendMessage(new DeviceConnectedMessage());

// Subscribers:
[MediatorMessageSink]
public void OnDeviceConnected(DeviceConnectedMessage msg)
{
    RefreshUI();
}
```

---

## Data Flow Summary: End-to-End

### Typical Operation Flow
```
USER INPUT (UI Layer)
        ↓
VALIDATION in ViewModel
        ↓
BUSINESS LOGIC (Service Layer)
        ↓
PROTOCOL COMMUNICATION (DLMS/Enigma/etc)
        ↓
DEVICE RESPONSE
        ↓
DATA PERSISTENCE (LocalStore/DB)
        ↓
STATE MANAGEMENT (App.UserContext, ObservableCollections)
        ↓
UI UPDATE via Data Binding
        ↓
USER SEES RESULT
```

### Example: Reading a Device Register
```
UI TextBox[Display Value]
        ↓
Binding: {Binding ReadValue.Value}
        ↓
ViewModel Property: ReadValue (RETIAMMValueInfo<decimal>)
        ↓
ViewModel.ReadRegisterCommand executes
        ↓
BusinessLogic.DeviceService.ReadRegisterAsync(registerId)
        ↓
Communication.IDLMSConnection.SendCommand()
        ↓
Device returns register value
        ↓
Service.ParseResponse() → decimal value
        ↓
ViewModel.ReadValue.SetValue(decimalValue)
        ↓
INotifyPropertyChanged triggers
        ↓
UI TextBox updates automatically
```

---

## Folder Organization by Concern

### RETIAMM (Presentation)
```
RETIAMM/
├─ Security/          ← Login & permission UI
├─ Device/            ← Device management UI
├─ WorkOrder/         ← Work order execution UI
├─ Configuration/     ← System configuration UI
├─ Commands/          ← Custom command implementations
├─ Bindings/          ← Custom XAML bindings
├─ CustomUI/          ← Custom controls & behaviors
├─ Helpers/           ← UI helpers & utilities
└─ RETIAMMViewModelBase.cs  ← Base class for all VMs
```

### RETIAMM.BL (Business Logic)
```
RETIAMM.BL/
├─ Security/          ← Authentication & authorization
├─ Devices/           ← Device management logic
│  ├─ Models/
│  └─ Services/
├─ WorkOrder/         ← Work order execution
├─ Domain/            ← Domain entities
├─ Services/          ← Shared services
└─ DBSchema/          ← Database context & migrations
```

### RETIAMM.Comm* (Communication)
```
RETIAMM.Comm/
├─ IDeviceConnection.cs    ← Common interface
├─ DeviceConnectionBase.cs  ← Shared logic
├─ DLMS/                    ← DLMS protocol
├─ Enigma/                  ← Enigma protocol
├─ IEC21/                   ← IEC21 protocol
├─ Modbus/                  ← Modbus protocol
└─ CTR/                     ← CTR protocol
```

---

## Summary: Vertical Slice Benefits

This architecture provides excellent **vertical slices** because:

1. **Clear Layer Separation** - Each layer has specific responsibilities
2. **Self-Contained Features** - Login, Device, WorkOrder are independent slices
3. **Reusable Patterns** - ViewModel, Service, DB patterns consistent across features
4. **Testable Design** - Each layer can be tested independently
5. **Observable Architecture** - Data flow is explicit and traceable
6. **Protocol Agnostic** - Same business logic works with different comm protocols

### To Add a New Feature:
1. Create XAML View + ViewModel in RETIAMM/[Feature]/
2. Create Service in RETIAMM.BL/[Feature]/
3. Create DB access in RETIAMM.BL/DBSchema/
4. Wire up in App.xaml.cs entry points
5. All communication protocols automatically available

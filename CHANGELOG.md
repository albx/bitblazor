# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Fixed
- [x] Fixed tooltip and popover staying on the old element when their child element is replaced (#109)

## [0.5.1] - 2026-12-30

### Changed
- [x] **Breaking:** Removed `TooltipTrigger.Manual` and `PopoverTrigger.Manual`, which had no API to show or hide the element (#110). Replace them with `Hover`, `Focus` and/or `Click`, or omit `Trigger` to use the component default. Programmatic control is tracked in #123

### Fixed
- [x] Fixed tooltip and popover behavior not updating after parameter changes (#122)
- [x] Fixed missing accessible roles on dropdown, pagination, and toolbar action items (#120)

## [0.5.0] - 2026-10-24

### Added

#### Components
- [x] **Tooltip** - New BitTooltip component for contextual hints (#89)
  - [x] TooltipPlacement and TooltipTrigger enumerations
  - [x] TooltipOptions - Configuration options for tooltip behavior
  - [x] Combinable trigger flags with accessible default focus support
- [x] **Popover** - New BitPopover component for contextual content panels (#89)
  - [x] PopoverPlacement and PopoverTrigger enumerations
  - [x] PopoverOptions - Configuration options for popover behavior
  - [x] Combinable trigger flags
- [x] **Pagination changer** - Page size selector for BitPagination with customizable templates and `aria-label` support (#95, #106)
  - [x] ChangerId for improved accessibility
- [x] **Toolbar dropdown** - BitToolbarDropdownItem for placing dropdown menus inside a toolbar (#99, #107)
  - [x] BitToolbarItemBase - Shared base class for toolbar items

#### Documentation
- [x] Tooltip component documentation
- [x] Popover component documentation
- [x] Pagination changer documentation
- [x] Toolbar dropdown documentation

### Changed
- [x] **Breaking:** `PaginationState` now exposes `PageSize`, `IsFirstPage`, and `IsLastPage`; code that constructs or deconstructs it must be updated (#95, #106)
- [x] Updated Bootstrap Italia version (#9)
- [x] Updated NuGet packages

### Fixed
- [x] Fixed dropdown item not closing its parent menu (#95)

## [0.4.0] - 2026-07-31

### Added

#### Components
- [x] **Toolbar** - BitToolbar component for grouping icon-based action items in a navigation bar (#98)
  - [x] BitToolbarItem - Individual action item sub-component
  - [x] BitToolbarDivider - Visual and semantic separator between items
  - [x] ToolbarSize enumeration
- [x] **Dropdown** - BitDropdown component for collapsible menus with no JavaScript interop required (#102)
  - [x] BitDropdownItem - Individual menu entry sub-component
  - [x] DropdownItemSize, DropdownMenuColor, DropdownMenuWidth, DropdownPosition enumerations
  - [x] ActivatorContext - Context type for custom activator templates
- [x] **BottomNav** - BitBottomNav component for mobile-optimized bottom navigation (#103)
  - [x] BitBottomNavItem - Individual navigation item sub-component
  - [x] Support for icons, badges, and alert indicators

#### Documentation
- [x] Toolbar component documentation
- [x] Dropdown component documentation
- [x] BottomNav component documentation

## [0.3.0] - 2026-05-30

### Added

#### Components
- [x] **Modal** - BitModal component for accessible modal dialogs with no JavaScript interop required (#87)
  - [x] ModalSize, ModalPosition, ModalType, ModalBackdrop enumerations
- [x] **Pagination** - BitPagination component for navigating large data sets split across multiple pages (#90)
  - [x] BitPageItem - Individual page item sub-component
  - [x] PaginationViewMode, PaginationAlignment enumerations
  - [x] PaginationState record struct for Simple mode template context
  - [x] Supports both interactive and static SSR render modes

#### Documentation
- [x] Modal component documentation
- [x] Pagination component documentation

### Changed
- [x] Updated NuGet packages
- [x] Updated Bootstrap Italia to version 2.18.1

## [0.2.3] - 2026-02-28

### Added

#### Components
- [x] **Breadcrumb** - BitBreadcrumb component for navigation breadcrumbs (#7)

#### Form Components
- [x] **SelectField** - BitSelectField component for dropdown selection with form integration (#38)
  - [x] BitSelectItem - Individual selectable option component
  - [x] BitSelectItemGroup - Option group component

#### Documentation
- [x] SelectField documentation
- [x] Breadcrumb documentation

### Changed
- [x] Updated Bootstrap Italia to version 2.17.5
- [x] Updated Bootstrap Italia to version 2.17.1 (#73)

### Fixed
- [x] Fixed validation classes in form components (#59)
- [x] CI/CD pipeline now correctly skips bitblazor-stories GHA in forked repositories (#75)

## [0.2.2] - 2026-01-16

### Added

#### Form Components
- [x] **Toggle** - BitToggle component for toggle/switch input with ToggleViewMode enumeration
- [x] **Checkbox** - BitCheckbox component for checkbox selection
- [x] **Radio** - Radio button components including:
  - [x] BitRadio - Individual radio button component
  - [x] BitRadioGroup - Group multiple radio buttons together

#### Documentation
- [x] Toggle documentation
- [x] Checkbox documentation
- [x] Radio documentation

## [0.2.1] - 2025-11-21

### Added

#### Form Components
- [x] **Datepicker** - BitDatepicker component for date selection
- [x] **Timepicker** - BitTimepicker component for time selection

#### Documentation
- [x] Datepicker documentation
- [x] Timepicker documentation

## [0.2.0] - 2025-10-24

### Added

#### Components
- [x] **Avatar** - Avatar component system including:
  - [x] BitAvatar - Main avatar component for displaying user profile pictures
  - [x] BitAvatarGroup - Group multiple avatars together
  - [x] BitAvatarGroupItem - Individual avatar item within a group
  - [x] PresenceStatus enumeration - Online, offline, busy status indicators
  - [x] UserStatus enumeration - User status types

#### Form Components
- [x] **TextField** - BitTextField component with TextFieldType enumeration for various input types
- [x] **PasswordField** - BitPasswordField component for secure password input
- [x] **NumberField** - BitNumberField component for numeric input with validation
- [x] **TextAreaField** - BitTextAreaField component for multi-line text input
- [x] BitFormComponentBase - Base class for all form components
- [x] BitInputFieldBase - Base class for input field components

#### Documentation
- [x] Avatar component documentation
- [x] Form components documentation
- [x] TextField documentation
- [x] PasswordField documentation
- [x] NumberField documentation
- [x] TextAreaField documentation

## [0.1.0] - 2025-08-19

### Added

#### Components
- [x] **Alert** - BitAlert component with AlertType enumeration
- [x] **Badge** - BitBadge component for displaying small status indicators
- [x] **Button** - BitButton component with ButtonBadge, ButtonType, and IconPosition support
- [x] **Card** - Comprehensive BitCard component system including:
  - [x] BitCard (main card component)
  - [x] CardBannerIcon
  - [x] CardBody
  - [x] CardDate
  - [x] CardFooter
  - [x] CardImage
  - [x] CardImageWrapper
  - [x] CardProfileHeader
  - [x] CardProfileIcon
  - [x] CardSignature
  - [x] CardSubtitle
  - [x] CardText
  - [x] CardTitle
  - [x] CardTitleIcon
  - [x] InlineCardContent

#### Core Features
- [x] BitComponentBase - Base class for all components
- [x] CssClassBuilder - Utility for building CSS classes
- [x] Color enumeration
- [x] Size enumeration
- [x] Variant enumeration
- [x] Typography enumeration
- [x] Ratio enumeration

#### Utilities
- [x] **Icon** - BitIcon component for displaying Bootstrap Italia SVG icons
  - [x] IconSize, IconColor, IconAlignment enumerations
  - [x] Icons static class with all Bootstrap Italia icon names

#### Infrastructure
- [x] .NET 9 support
- [x] Bootstrap Italia styling integration
- [x] Comprehensive documentation structure
- [x] Test project setup
- [x] Stories project for component showcasing

### Initial Release
This is the initial release of BitBlazor, providing a foundation of accessible Blazor components styled with Bootstrap Italia.

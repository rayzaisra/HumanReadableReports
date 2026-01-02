# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/)
and this project adheres to [Semantic Versioning](https://semver.org/).

---

## [1.0.0] - 2025-01-01

### Added

* Initial stable release of **HumanReadableReports**
* Fluent API for defining reports in readable, chainable syntax
* Support for Excel (.xlsx) output using EPPlus
* Support for HTML output (standalone HTML)
* Support for CSV export
* Automatic column detection from `DataTable`
* Manual column definition with display names
* Date formatting with custom formats
* Currency formatting (IDR, USD, EUR, GBP)
* Number and percentage formatting
* Grouping support:

  * By day
  * By month
  * By year
  * By custom value
* Automatic subtotal calculation per group
* Automatic grand total calculation
* "Explain Like I'm Five" human-readable report summary
* Clean architecture separation:

  * Definition layer
  * Processing layer
  * Rendering layer
* Thread-safe report generation
* Unit-testable core processing logic

### Dependencies

* EPPlus 4.5.3.3
* .NET Framework 4.5.2+

---

## [Unreleased]

### Planned

* .NET Standard / .NET Core support
* PDF renderer
* Custom Excel styling configuration
* Streaming support for very large datasets
* Localization for explanations and summaries

---

> **Note**
> Versions prior to `1.0.0` were internal development builds and are not listed here.

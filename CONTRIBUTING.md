# Contributing to HumanReadableReports

First of all, thank you for considering contributing to **HumanReadableReports** ❤️

Contributions of all kinds are welcome: bug reports, feature requests, documentation improvements, and code.

---

## 📋 Code of Conduct

By participating in this project, you agree to:

* Be respectful and professional
* Provide constructive feedback
* Focus on improving the project

Harassment, discrimination, or abusive behavior will not be tolerated.

---

## 🧭 How Can I Contribute?

### 🐞 Reporting Bugs

If you find a bug:

1. Check existing [GitHub Issues] to avoid duplicates
2. Open a new issue and include:

   * Clear title
   * Steps to reproduce
   * Expected behavior
   * Actual behavior
   * Sample code or data (if possible)
   * .NET Framework version

---

### 💡 Suggesting Features

Feature requests are welcome!

When suggesting a feature, please include:

* The problem you are trying to solve
* Why the current implementation is insufficient
* A proposed solution or API example

---

### 🛠️ Contributing Code

#### 1. Fork the Repository

Create your own fork of the repository on GitHub.

#### 2. Create a Branch

Use a descriptive branch name:

```bash
feature/add-pdf-renderer
bugfix/fix-currency-rounding
```

#### 3. Follow Coding Standards

* Language: **C# 7.3**
* Target: **.NET Framework 4.5.2+**
* Follow existing project structure and naming conventions
* Keep methods small and focused
* Prefer readability over cleverness

---

### 🧱 Architecture Guidelines

Please respect the existing clean architecture:

* **Definition**: Fluent API, user-facing configuration
* **Processing**: Business logic, grouping, totals
* **Rendering**: Output generation (Excel, HTML, CSV)

Do **not** mix rendering logic into processing logic.

---

### 🧪 Tests

* Add unit tests for new features or bug fixes
* Ensure all existing tests pass before submitting a PR
* Focus tests on business logic (processing layer)

Example test areas:

* Grouping logic
* Subtotal and grand total calculations
* Formatting consistency

---

### 📝 Documentation

If your change affects usage:

* Update `README.md`
* Add examples if necessary
* Keep documentation concise and clear

---

## ✅ Pull Request Checklist

Before submitting a Pull Request, ensure:

* [ ] Code builds successfully
* [ ] Tests pass
* [ ] New functionality includes tests
* [ ] Documentation is updated
* [ ] No breaking changes without discussion

---

## 🔄 Versioning

This project follows **Semantic Versioning**:

* **MAJOR**: Breaking changes
* **MINOR**: Backward-compatible features
* **PATCH**: Bug fixes

---

## 📦 Dependency Policy

* Keep dependencies minimal
* Avoid introducing heavy or commercial dependencies
* Any new dependency must be justified in the PR description

---

## 📜 License

By contributing, you agree that your contributions will be licensed under the **MIT License**.

---

## 🙏 Thank You

Your contributions make this project better for everyone.

If you have questions, feel free to open an issue or start a discussion.

**Happy coding! 🚀**

# 🧠 PersonaOps - Week 1 Project (Ship It: GenAI for Developers)

**PersonaOps** is a lightweight ASP.NET Core Web API that generates persona-controlled content using the OpenAI API (or OpenRouter).  
It was built as part of the *"Ship It: GenAI for Developers"* program — Week 1 project: **Persona-Driven Content Creator**.

---

## 🚀 What You’ll Build

- ⚙️ **Tiny LLM microservice** for persona-controlled content generation.
- 💬 Strict JSON output contracts.
- 🧩 Modular service layer for easy extension.
- 📊 Logging and structured responses.
- 🧠 Ready for safety, metrics, and evaluation extensions.

---

## 📁 Project Structure

PersonaOpsV01/
│
├── Controllers/
│   └── PersonaOpsController.cs        # API endpoint /PersonaOps/generate
│
├── Services/
│   ├── OpenAIService.cs               # Handles LLM API communication
│   └── MyOpenAIDetails.cs             # Holds API configuration
│
├── Models/
│   └── PersonaRequest.cs              # Request model (personaName + prompt)
│
├── Program.cs                         # Dependency injection and app pipeline
├── appsettings.json                   # Optional API key storage
└── README.md                          # This file

---

## ⚙️ Setup Instructions

1. Clone or extract the project
2. Add your API key
3. Run using .NET CLI

---

## 🔍 Testing the API

Use **curl** or **Postman** to test:
```bash
curl -X POST "https://localhost:7005/PersonaOps/generate" -H "Content-Type: application/json" -d '{"personaName": "teacher","prompt": "Explain gravity to a 10-year-old"}'
```

Expected response:
```json
{ "personaName": "teacher", "responseJson": "{ "text": "Gravity is the invisible force..." }" }
```

---

## 🧱 Possible Extensions

- Persona presets
- Metric tracking
- Validation and safety layers

---

## 👨‍💻 Author

**Mohamed Tharwat**  
Built for *Ship It: GenAI for Developers* (Week 1).

---

## 📝 License
Open-source under the MIT License.

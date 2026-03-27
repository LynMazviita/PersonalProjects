# Developer Memory AI API

##  Overview

**Developer Memory AI** is a backend system designed to help developers search, understand, and recall past code, commits, and errors across multiple projects.

It acts like **“Google for your coding history”**, using AI-powered embeddings and Retrieval-Augmented Generation (RAG) to provide intelligent answers based on your codebase.

---

##  Features

*  Index entire code repositories
*  Generate embeddings using local AI (Ollama)
*  Ask natural language questions about your code
*  Retrieve relevant code snippets and context
*  Fast semantic search using vector similarity

---

##  Tech Stack

| Layer         | Technology                |
| ------------- | ------------------------- |
| Backend       | ASP.NET Core (C#)         |
| AI Models     | Ollama (nomic-embed-text) |
| Database      | SQL Server                |
| Frontend      | React                     |
| Communication | REST API                  |

---

##  Project Structure

```
DeveloperMemoryAI/
│
├── Controllers/
│   ├── RepositoryController.cs
│   └── RagController.cs
│
├── Services/
│   ├── EmbeddingService.cs
│   ├── GitService.cs
│   └── RagService.cs
│
├── Models/
│   ├── Commit.cs
│   ├── ErrorLog.cs
│   └── Embedding.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
└── Program.cs
```

---

##  Setup Instructions

### 1. Clone the Repository

```bash
git clone <your-repo-url>
cd DeveloperMemoryAI
```

---

### 2. Install Dependencies

```bash
dotnet restore
```

---

### 3. Set Up Database

* Create a SQL Server database
* Update your connection string in `appsettings.json`

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=DeveloperMemoryAI;Trusted_Connection=True;"
}
```

Run migrations:

```bash
dotnet ef database update
```

---

### 4. Install Ollama

Download and install Ollama, then run:

```bash
ollama pull nomic-embed-text
```

Ensure Ollama is running:

```bash
ollama list
```

---

### 5. Run the API

```bash
dotnet run
```

API will be available at:

```
https://localhost:7077
```

Swagger UI:

```
https://localhost:7077/swagger
```

---

##  API Endpoints

###  Index Repository

**POST** `/api/repository/index`

Indexes a local repository and stores embeddings.

**Request Body:**

```json
{
  "repoPath": "C:\\Projects\\MyRepo"
}
```

---

### 🔹 Ask Question

**GET** `/api/rag/ask?question=your-question`

Returns an AI-generated answer based on your codebase.

**Example:**

```
/api/rag/ask?question=How does login work?
```

**Response:**

```json
{
  "answer": "Login is handled via JWT authentication...",
  "context": [
    "AuthController.cs...",
    "UserService.cs..."
  ]
}
```

---

##  How It Works

1. **Indexing**

   * Reads code files and commits
   * Generates embeddings using Ollama
   * Stores embeddings in SQL Server

2. **Querying**

   * Converts question into embedding
   * Finds similar code snippets
   * Sends context to AI model
   * Returns structured answer

---

##  Known Limitations

* Currently stores embeddings as JSON (not vector-optimized)
* No authentication implemented yet
* Not optimized for very large repositories (initial version)

---

##  Future Improvements

*  User authentication & multi-project support
*  Vector database integration (e.g., Pinecone, FAISS)
*  Better ranking and relevance scoring
*  UI dashboard for insights
*  Real-time indexing (watch file changes)

---

##  Contributing

Contributions are welcome!

1. Fork the repo
2. Create a feature branch
3. Submit a pull request

---

##  License

This project is for learning and development purposes.

---

##  Vision

To build an intelligent assistant that helps developers:

* Understand legacy code instantly
* Debug faster
* Retain knowledge across projects

---

**Developer Memory AI = Your second brain for code**

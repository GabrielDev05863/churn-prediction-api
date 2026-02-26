📊 Churn Prediction API



Machine Learning powered REST API built with ML.NET and ASP.NET Core



🚀 Overview



This project is a production-style REST API that predicts customer churn using Machine Learning.



It demonstrates how to:



Train a binary classification model with ML.NET



Serve predictions through an ASP.NET Core Web API



Retrain the model via an HTTP endpoint



Document the API using Swagger



This project simulates a real-world SaaS churn prediction system.



🧠 Problem Statement



Customer churn is a major challenge for subscription-based businesses.



This API predicts whether a customer is likely to cancel a service based on behavioral and demographic data.



🏗 Architecture



Solution structure:



ChurnSolution

&nbsp;├── Churn.API        (ASP.NET Core Web API)

&nbsp;├── Churn.ML         (Model training logic)

&nbsp;├── Data

&nbsp;│    └── churn-data.csv

&nbsp;├── model.zip

&nbsp;└── README.md

🛠 Technologies Used



.NET 8



ASP.NET Core Web API



ML.NET



Swagger (Swashbuckle)



C#



📌 Features



✅ Customer churn prediction endpoint



✅ Model retraining endpoint



✅ Swagger UI for testing



✅ Clean layered architecture



✅ Model persistence (model.zip)



🔎 API Endpoints

1️⃣ Predict Churn



POST /api/prediction



Request Example:

{

&nbsp; "idade": 45,

&nbsp; "tempoCliente": 12,

&nbsp; "frequenciaUso": 1,

&nbsp; "reclamacoes": 3,

&nbsp; "valorPago": 89.90

}

Response Example:

{

&nbsp; "vaiCancelar": true,

&nbsp; "probability": 0.82

}

2️⃣ Retrain Model



POST /api/prediction/retrain



Retrains the model using the CSV dataset and overwrites the existing model file.



Response:



Model retrained successfully.

▶ How to Run



Clone the repository



git clone https://github.com/your-username/churn-prediction-api.git



Navigate to the API folder



cd Churn.API



Restore dependencies



dotnet restore



Run the project



dotnet run



Open Swagger UI



http://localhost:5140/swagger

📈 Machine Learning Details



Binary classification problem



Trainer: SDCA Logistic Regression



Feature engineering via column concatenation



Model saved as model.zip



Retrainable via API endpoint



🎯 Project Purpose



This project was built to demonstrate:



End-to-end Machine Learning integration



Clean API architecture



Practical business application of AI



Production-ready backend structure



🔮 Future Improvements



Model evaluation metrics endpoint



Model versioning



Docker containerization



Cloud deployment (Azure / AWS)



Authentication \& authorization



Frontend dashboard



👨‍💻 Author



Gabriel Alves

Backend Developer | .NET | Machine Learning


import pandas as pd
import matplotlib.pyplot as plt
import seaborn as sns

# Load the CSV file
file_path = "GMT+8 Studio - MailMayhem Playtesting.csv"  # Update with the correct path if needed
feedback_df = pd.read_csv(file_path)

# Define the columns for ratings
rating_columns = [
    "Threat: Obstacles",
    "Threat: Hunger",
    "Movement Intuitive",
    "Visuals",
    "Audio",
    "Mini-map Helpful",
    "Nav Arrow Helpful"
]

# Visualization 1: Bar chart for average ratings of key aspects
sns.set(style="whitegrid")
average_ratings = feedback_df[rating_columns].mean().sort_values(ascending=False)

plt.figure(figsize=(10, 6))
sns.barplot(x=average_ratings.values, y=average_ratings.index, palette="viridis")
plt.title("Average Ratings of Key Aspects", fontsize=16)
plt.xlabel("Average Rating", fontsize=12)
plt.ylabel("Aspect", fontsize=12)
plt.tight_layout()
plt.show()
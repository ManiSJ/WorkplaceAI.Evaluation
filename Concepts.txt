Let's use your WorkplaceAI.Evaluation project to understand these three metrics with a simple example.

Imagine a worker sends this enquiry:
“My boss hasn't paid me for the extra hours I worked.”

Your classifier must identify the correct category: Pay.
- Accuracy: How often does the classifier get all enquiries right?
- Precision: When the classifier says an enquiry is about Pay, how often is it correct?
- Recall: Of all enquiries that really are about Pay, how many did the classifier find?
1. Understand with 10 enquiries
Suppose your evaluation dataset contains 10 enquiries. Four are genuinely about Pay, and six are about other categories.

Your classifier produces these results:

3 correct Pay predictions

Three real Pay enquiries were correctly identified as Pay.

3



1 missed Pay enquiry

A real Pay enquiry was classified as Other.

1



2 incorrect Pay predictions

Two enquiries about other topics were incorrectly classified as Pay.

2



4 correct non-Pay predictions

Four other enquiries were correctly classified into non-Pay categories.

4


So, out of 10 enquiries, the classifier got 7 correct and 3 wrong.
2. Accuracy — how often is it right overall?
Accuracy counts all correct predictions across all categories.

Accuracy=Correct predictions/All predictions

In our example:
\[
\frac{3+4}{10}=\frac{7}{10}=\boxed{70\%}
\]

The classifier correctly classified 7 out of 10 enquiries.
3. Precision — when it says Pay, can you trust it?
The classifier predicted Pay for 5 enquiries:
- 3 really were about Pay.
- 2 were not about Pay.
Therefore:
\[
\text{Precision}=\frac{3}{3+2}=\boxed{60\%}
\]

Meaning: Whenever the classifier says Pay, it is correct 60% of the time in this example.

Low precision means the classifier is incorrectly labelling too many other enquiries as Pay.
4. Recall — how many real Pay enquiries did it find?
There were 4 genuine Pay enquiries in the dataset:
- The classifier found 3.
- It missed 1 by labelling it Other.
Therefore:
\[
\text{Recall}=\frac{3}{3+1}=\boxed{75\%}
\]

Meaning: The classifier found 75% of all the genuine Pay enquiries.

Low recall means the classifier is missing enquiries that belong to Pay.
5. Compare the three metrics
Metric	Calculation	Result	What it tells you
Accuracy	7 correct / 10	70%	Overall correctness
Precision for Pay	3 correct Pay / 5 predicted Pay	60%	Reliability of Pay predictions
Recall for Pay	3 correct Pay / 4 real Pay	75%	Coverage of real Pay enquiries

Notice that accuracy is measured across all categories, while precision and recall here are measured specifically for Pay. You calculate precision and recall separately for Leave, Dismissal, WorkingHours and Other too.

1. Formulas
Accuracy
\[
\text{Accuracy}={TP+TN}/{TP+TN+FP+FN}
\]

Out of all predictions, how many were correct?


Precision
\[
\text{Precision}={TP}/{TP+FP}
\]

Out of all items predicted as positive, how many were actually positive?


Recall
\[
\text{Recall}={TP}/{TP+FN}
\]

Out of all actual positive items, how many did the model correctly identify?


2. What do TP, TN, FP and FN mean?
Imagine your LLM classifies support tickets as either Urgent or Not Urgent.
Term	Meaning	Example
TP — True Positive	Correctly predicted positive	Urgent ticket predicted as Urgent
TN — True Negative	Correctly predicted negative	Not Urgent predicted as Not Urgent
FP — False Positive	Incorrectly predicted positive	Not Urgent predicted as Urgent
FN — False Negative	Incorrectly predicted negative	Urgent predicted as Not Urgent
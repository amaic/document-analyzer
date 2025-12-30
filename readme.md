# Document Analyzer

## Brief description
This application analyzes PDF documents and extracts the text while preserving contextual relationships and structures such as tables. 
Markdown is used as the output format.
In a further processing step, the document type is determined, and its individual properties are extracted and saved as JSON.

## Prerequisites
- LM Studio with OpenAI API enabled
- LLMs: olmocr-2-7b-1025, qwen/qwen3-32b
- olmocr-2-7b-1025: set prompt template to "ChatML", increase context length to at least 8000 tokens
- qwen/qwen3-32b: increase context length to at least 16000 tokens

package com.org.sappPT.errors;

public class SAException extends Exception {
	
	public SAException(){}
    public  SAException(String _Description){
        this.ErrorCode = ErrorCodes.REQUIRED_FIELD;
        this.ErrorDescription = _Description;
    }
    public SAException(Integer _Code, String _Description, Integer _Severity){
        this.ErrorCode = _Code;
       	this.ErrorDescription = _Description;
       	this.Severity = _Severity;
    }
   
    public Integer getErrorCode() {
		return ErrorCode;
	}
	public void setErrorCode(Integer errorCode) {
		ErrorCode = errorCode;
	}
	public Integer getSeverity() {
		return Severity;
	}
	public void setSeverity(Integer severity) {
		Severity = severity;
	}
	public String getErrorDescription() {
		return ErrorDescription;
	}
	public void setErrorDescription(String errorDescription) {
		ErrorDescription = errorDescription;
	}

	public Integer ErrorCode;

   
    public Integer Severity;

   
    public String ErrorDescription;

}

package com.org.sappPT.utils;

import java.io.File;
import java.io.FileFilter;

public class FotoFileFilter implements FileFilter {

	  public boolean accept(File pathname) {

	    if (pathname.getName().startsWith("foto_"))
	      return true;
	    return false;
	  }
	}

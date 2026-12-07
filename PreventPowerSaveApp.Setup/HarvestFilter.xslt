<?xml version="1.0" encoding="utf-8"?>
<!-- Applied by heat.exe (-t) to AppFiles.wxs: leaves out debug symbols (*.pdb), which the installer does not need. -->
<xsl:stylesheet version="1.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:wix="http://schemas.microsoft.com/wix/2006/wi">

  <xsl:output method="xml" indent="yes" />

  <xsl:key name="pdb"
           match="wix:Component[substring(wix:File/@Source, string-length(wix:File/@Source) - 3) = '.pdb']"
           use="@Id" />

  <xsl:template match="@* | node()">
    <xsl:copy>
      <xsl:apply-templates select="@* | node()" />
    </xsl:copy>
  </xsl:template>

  <xsl:template match="wix:Component[key('pdb', @Id)]" />
  <xsl:template match="wix:ComponentRef[key('pdb', @Id)]" />

</xsl:stylesheet>

<!-- Main Application Template. 
     Note that you have classes from bootstrap available to you.
     See https://getbootstrap.com/docs/4.5/getting-started/introduction/ for reference on bootstrap -->
<template>
  <div id="app" > <!-- If you start to get random styling you don't like, remove container from this div -->  
    <nav-bar />
    <router-view />
  </div>
</template>

<script>
import NavBar from './components/NavBar.vue';

export default {
  components : {
    NavBar,
  
  }
}
</script>

<!-- Application-Wide Styles go here. 
     Any valid CSS or SCSS is allowable here. See https://sass-lang.com/documentation/style-rules for info on SCSS -->
<style lang="scss">

.vsc-initialized{
  background: rgb(132, 128, 136);
  height: 100%;
  // height: 100vh;
  overflow: hidden;
  
}

#app {
  background-color:#FAD397;
  height: 100vh;
  width: 100vw;
  overflow: hidden;
}

.form-container {
  max-width: 500px;
  margin: auto;
  background: white;
  padding: 10px;
  overflow: hidden;
  height: 100vw;
}

.form-container > button {
  color: white;
  background-color: black;
  margin: 1em;
  text-align: center;
  align-items: center;
}
@import './styles/colors.scss';

// Import the bootstrap styles. If you want to override Bootstrap colors, it needs to happen above this line
@import '../node_modules/bootstrap/scss/bootstrap';

// Your custom styles go below this point
</style>
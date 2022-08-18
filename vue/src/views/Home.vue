<template>
  <div class="home">
    <h1>Welcome to QuizIt!</h1>
    <!-- <p>Welcome to QuizProduct!</p> -->
    <deck-list v-if="$store.state.token" />
    <div class="head" v-if="!$store.state.token">
      <h2 class="header">
        Welcome to QuizIt, a fun flashcard app that is designed for everyone,
        from children in elementary school, to adults studying in college!
      </h2>
      <div class="body">
      <h3>What does our app let you do?</h3>
      <h4>
        Great question! Within our app, you can do many things, including:
      </h4>
      </div>
      <ul class="features">
        <li>Create Decks</li>
        <li>Create Flashcards</li>
        <li>Start and Finish Study Sessions</li>
        <li>Get Detailed Results After Study Sessions</li>
        <li>Edit Cards and Decks</li>
        <li>Create Multiple Decks</li>
      </ul>
      <h2 class="footer">Think you might like it? <router-link v-bind:to="{name: 'login'}"><i>Try it Out!</i></router-link></h2>
    </div>
  </div>
</template>

<script>
import DeckList from "../components/DeckList.vue";
export default {
  name: "home",
  components: {
    DeckList,
  },
};
</script>
<style>
.home {
  padding: 2rem 4rem;
  height: 100vh;
  width: 100vw;
}

.home > h1 {
  display: flex;
  justify-content: center;
  margin-bottom: 4rem;
  font-family: "DynaPuff";
}

.container > .class > h1 {
  background: black;
  margin-bottom: 10px;
}
.header {
  display: flex;
  justify-content: center;
}
</style>
